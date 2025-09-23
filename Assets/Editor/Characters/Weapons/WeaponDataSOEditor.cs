using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Components.ComponentData.EditorData;
using Characters.Weapons.Core;
using Characters.Weapons.Core.WeaponInterface;
using Characters.Weapons.Data;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using ValidationLevel = Characters.Weapons.Components.ComponentData.EditorData.ValidationLevel;

namespace Editor.Characters.Weapons
{
    [CustomEditor(typeof(WeaponData_SO))]
    public class WeaponDataSOEditor : UnityEditor.Editor
    {
        private List<Type> data_comp_types_ = new();

        private WeaponData_SO data_so_;

        private bool show_force_update_buttons_;
        private bool show_add_component_buttons_;

        private SerializedProperty componentDataProperty;

        // 用于存储错误信息和其对应的组件索引
        private readonly List<(int index, ValidationResult result)> validation_issues_ = new();

        // 用于控制震动效果的状态变量
        private int shaking_component_index_ = -1; // -1表示没有组件在震动
        private double shake_start_time_;
        private const float SHAKE_DURATION = 0.5f; // 震动持续时间（秒）
        private const float SHAKE_AMPLITUDE = 5f; // 震动幅度（像素）
        private const float SHAKE_FREQUENCY = 25f; // 震动频率

        // 搜索相关
        private string components_search_query_ = "";
        private string add_component_search_query_ = "";
        private SearchField components_search_field_;
        private SearchField add_component_search_field_;

        private readonly Dictionary<string, bool> folder_states_ = new();

        private void OnEnable()
        {
            data_so_ = target as WeaponData_SO;
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var types = assemblies.SelectMany(assembly => assembly.GetTypes());
            data_comp_types_ = types.Where(type =>
                    type.IsSubclassOf(typeof(WeaponComponentData)) && !type.ContainsGenericParameters && type.IsClass)
                .ToList();

            componentDataProperty = serializedObject.FindProperty("component_data_");

            EditorApplication.update += OnEditorUpdate;

            components_search_field_ = new SearchField();
            add_component_search_field_ = new SearchField();
        }

        private void OnDisable()
        {
            EditorApplication.update -= OnEditorUpdate;
        }

        private void OnEditorUpdate()
        {
            // 如果有组件在震动，持续重绘Inspector以实现动画效果
            if (shaking_component_index_ != -1) Repaint();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            CollectAllValidationIssues();
            DrawGlobalIssuePanel();

            // 手动绘制component_data_
            DrawPropertiesExcluding(serializedObject, "component_data_", "m_Script");

            EditorGUILayout.Space();

            DrawSearchableComponentList();

            SyncDependencies();

            show_force_update_buttons_ = EditorGUILayout.Foldout(show_force_update_buttons_, "Force Update");
            if (show_force_update_buttons_)
                if (GUILayout.Button("Update component data"))
                    foreach (var item in data_so_.ComponentData)
                    {
                        item.InitializeAttackData(data_so_.NumberOfAttacks);
                        item.SetComponentName();
                    }

            DrawAddComponentMenu();

            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// Draws a searchable list of weapon components within the Unity Editor inspector.
        /// This method provides a search toolbar to filter components by name, dynamically handles
        /// drawing component properties based on specified order and layout, and ensures visual clarity
        /// with features such as indenting and spacing.
        /// The method performs the following tasks:
        /// 1. Displays a search bar for filtering components.
        /// 2. Iterates through the list of weapon components and filters them based on the current search query.
        /// 3. Dynamically renders the UI for each component along with its respective icon and type.
        /// 4. Handles special visual effects, such as "shaking" the inspected component based on internal state.
        /// 5. Provides robust spacing and layout formatting, including responding to changes in property height.
        /// Intended for use within custom Unity Editor scripts and specifically tailored to manage instances of `WeaponData_SO`.
        /// </summary>
        private void DrawSearchableComponentList()
        {
            EditorGUILayout.LabelField("Weapon Components", EditorStyles.boldLabel);

            // 绘制组件列表的搜索框
            components_search_query_ = components_search_field_.OnToolbarGUI(components_search_query_);

            EditorGUI.indentLevel++;
            for (var i = 0; i < componentDataProperty.arraySize; i++)
            {
                var dataInstance = data_so_.ComponentData[i];
                if (dataInstance == null) continue;

                // [核心] 应用搜索过滤器
                if (!string.IsNullOrWhiteSpace(components_search_query_) &&
                    !IsComponentMatch(dataInstance, components_search_query_))
                    continue;

                var componentProp = componentDataProperty.GetArrayElementAtIndex(i);

                // 步骤1: 预订空间并获取其Rect
                var propertyHeight = EditorGUI.GetPropertyHeight(componentProp, true);
                var controlRect = GUILayoutUtility.GetRect(EditorGUIUtility.currentViewWidth, propertyHeight);

                // 检查并应用震动效果
                if (i == shaking_component_index_)
                {
                    var timeSinceShake = EditorApplication.timeSinceStartup - shake_start_time_;
                    if (timeSinceShake < SHAKE_DURATION)
                    {
                        var offsetX = Mathf.Sin((float)timeSinceShake * SHAKE_FREQUENCY) * SHAKE_AMPLITUDE;
                        controlRect.x += offsetX;
                        GUI.color = new Color(1f, 0.6f, 0.6f); // 淡红色
                    }
                    else
                    {
                        shaking_component_index_ = -1;
                    }
                }

                var icon = WeaponComponentEditorUtility.Instance.GetIcon(dataInstance.GetType());
                var title = new GUIContent($" {dataInstance.GetType().Name}", icon);

                // 步骤2: 使用 EditorGUI 在计算好的 Rect 中绘制
                EditorGUI.PropertyField(controlRect, componentProp, title, true);

                GUI.color = Color.white;
                EditorGUILayout.Space(5); // 保持元素间的间距
            }

            EditorGUI.indentLevel--;
        }

        /// <summary>
        /// Determines whether a given weapon component matches a specified search query.
        /// This method checks if the component's type name, as well as its private fields `name_` and `description_`,
        /// contain the query string, which is compared case-insensitively.
        /// </summary>
        /// <param name="data">The weapon component data to evaluate for a match.</param>
        /// <param name="query">The search query string used to evaluate the component.</param>
        /// <returns>Returns <c>true</c> if the component matches the search query; otherwise, <c>false</c>.</returns>
        private bool IsComponentMatch(WeaponComponentData data, string query)
        {
            query = query.ToLower();
            // 搜索类型名
            if (data.GetType().Name.ToLower().Contains(query)) return true;

            // 通过反射搜索 name_ 和 description_ 字段
            var type = data.GetType();
            var nameField = type.GetField("name_", BindingFlags.NonPublic | BindingFlags.Instance);
            if (nameField != null)
            {
                var nameVal = nameField.GetValue(data) as string;
                if (!string.IsNullOrEmpty(nameVal) && nameVal.ToLower().Contains(query)) return true;
            }

            var descField = type.GetField("description_",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            if (descField != null)
            {
                var descVal = descField.GetValue(data) as string;
                if (!string.IsNullOrEmpty(descVal) && descVal.ToLower().Contains(query)) return true;
            }

            return false;
        }

        private void DrawAddComponentMenu()
        {
            show_add_component_buttons_ = EditorGUILayout.Foldout(show_add_component_buttons_, "Add Component", true);
            if (!show_add_component_buttons_) return;
            // 绘制添加菜单的搜索框
            add_component_search_query_ = add_component_search_field_.OnToolbarGUI(add_component_search_query_);

            // 按文件夹路径对组件类型进行分组
            var groupedComponents = data_comp_types_
                .Where(t => string.IsNullOrWhiteSpace(add_component_search_query_) ||
                            t.Name.ToLower().Contains(add_component_search_query_.ToLower()))
                .GroupBy(WeaponComponentEditorUtility.Instance.GetCategory)
                .OrderBy(g => g.Key);

            foreach (var group in groupedComponents)
            {
                var path = group.Key;
                // 使用 Foldout 来创建文件夹
                var isExpanded = folder_states_.GetValueOrDefault(path, false);

                // 如果在搜索，默认展开所有文件夹
                if (!string.IsNullOrWhiteSpace(add_component_search_query_)) isExpanded = true;

                folder_states_[path] = EditorGUILayout.Foldout(isExpanded, path, true);

                if (!folder_states_[path]) continue;

                EditorGUI.indentLevel++;
                foreach (var type in group)
                {
                    var icon = WeaponComponentEditorUtility.Instance.GetIcon(type);
                    var content = new GUIContent($" {type.Name}", icon);

                    if (!GUILayout.Button(content, EditorStyles.miniButtonLeft)) continue;

                    if (Activator.CreateInstance(type) is not WeaponComponentData comp) return;
                    comp.InitializeAttackData(data_so_.NumberOfAttacks);

                    data_so_.AddData(comp);

                    EditorUtility.SetDirty(data_so_);
                }

                EditorGUI.indentLevel--;
            }
        }

        private void CollectAllValidationIssues()
        {
            validation_issues_.Clear();
            if (!data_so_ || data_so_.ComponentData == null) return;

            for (var i = 0; i < data_so_.ComponentData.Count; i++)
            {
                var dataInstance = data_so_.ComponentData[i];

                var results = dataInstance?.OnValidate();
                if (results is { Count: > 0 })
                    foreach (var result in results)
                        validation_issues_.Add((i, result));
            }
        }


        private void DrawGlobalIssuePanel()
        {
            if (validation_issues_.Count == 0) return;

            // 根据最严重的错误等级决定HelpBox的类型
            var highestLevel = validation_issues_.Max(issue => issue.result.Level);
            var messageType = MessageType.Info;
            switch (highestLevel)
            {
                case ValidationLevel.Warning: messageType = MessageType.Warning; break;
                case ValidationLevel.Error: messageType = MessageType.Error; break;
            }

            EditorGUILayout.HelpBox($"发现 {validation_issues_.Count} 个配置问题:", messageType);

            // 在HelpBox下面绘制可点击的列表
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            foreach (var issue in validation_issues_)
            {
                // 获取对应等级的图标
                var icon = GetIconForLevel(issue.result.Level);
                var content = new GUIContent($" {issue.result.Message}", icon);

                // 使用GUI.skin.label样式，让它看起来不像一个凸起的按钮
                if (GUILayout.Button(content, GUI.skin.label))
                {
                    shaking_component_index_ = issue.index;
                    shake_start_time_ = EditorApplication.timeSinceStartup;
                    componentDataProperty.GetArrayElementAtIndex(issue.index).isExpanded = true;
                }
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space();
        }

        /// <summary>
        /// Retrieves the corresponding icon for a specified validation level.
        /// The icons are represented by Unity's Editor GUI utility content, providing a visual
        /// indicator for various levels of validation (info, warning, or error).
        /// </summary>
        /// <param name="level">The validation level (Info, Warning, or Error) for which the icon is required.</param>
        /// <returns>A Texture representing the appropriate editor icon for the given validation level. Returns null if the level is unrecognized.</returns>
        private Texture GetIconForLevel(ValidationLevel level)
        {
            switch (level)
            {
                case ValidationLevel.Info: return EditorGUIUtility.IconContent("console.infoicon").image;
                case ValidationLevel.Warning: return EditorGUIUtility.IconContent("console.warnicon").image;
                case ValidationLevel.Error: return EditorGUIUtility.IconContent("console.erroricon").image;
                default: return null;
            }
        }

        private void SyncDependencies()
        {
            if (data_so_.ComponentData==null || data_so_.ComponentData.Count == 0)
            {
                return;
            }
            var hasChanged = false;

            // --- 1. 引用计数 & 依赖收集 ---
            // 使用字典来存储每种依赖类型的引用次数
            var referenceCounts = new Dictionary<Type, int>();

            foreach (var componentData in data_so_.ComponentData)
            foreach (var dependencyType in componentData.GetRequiredDataDependencies())
                if (!referenceCounts.TryAdd(dependencyType, 1))
                    referenceCounts[dependencyType]++;

            // --- 2. 添加缺失的依赖 (任何被引用次数 > 0 的都应该存在) ---
            foreach (var kvp in referenceCounts)
            {
                var requiredType = kvp.Key;
                if (data_so_.GetData(requiredType) == null)
                    // 如果组件被需要但不存在，则添加它
                    if (Activator.CreateInstance(requiredType) is WeaponComponentData newDependency)
                    {
                        newDependency.InitializeAttackData(data_so_.NumberOfAttacks);
                        data_so_.AddData(newDependency);
                        Debug.Log($"<color=green>自动添加依赖: {requiredType.Name} (引用计数: {kvp.Value})</color>");
                        hasChanged = true;
                    }
            }

            // --- 3. 移除引用为0的可管理依赖 ---
            var componentsToRemove = new List<WeaponComponentData>();
            foreach (var componentData in data_so_.ComponentData)
            {
                var componentType = componentData.GetType();

                // 检查条件：
                // a) 它是一个可被管理的依赖 (实现了 IManagedDependency)
                // b) 它的引用计数为 0 (即不在 referenceCounts 字典的键中)
                if (componentData is IManagedDependency && !referenceCounts.ContainsKey(componentType))
                    componentsToRemove.Add(componentData);
            }

            if (componentsToRemove.Any())
                foreach (var componentToRemove in componentsToRemove)
                {
                    data_so_.RemoveData(componentToRemove);
                    Debug.Log($"<color=orange>自动移除依赖: {componentToRemove.GetType().Name} (引用计数降为 0)</color>");
                    hasChanged = true;
                }

            if (hasChanged) EditorUtility.SetDirty(data_so_);
        }
    }
}