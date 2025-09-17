using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    public class EditorHelper : MonoBehaviour
    {
        [MenuItem("EditorHelper/SliceSprites")]
        [Obsolete("Obsolete")]
        private static void SliceSprites()
        {
            // 1. 设置每个切片的宽度和高度
            var sliceWidth = 64;
            var sliceHeight = 64;

            // 2. 设置包含精灵图集的文件夹路径 (该文件夹必须在 'Assets/Resources/' 下)
            // 例如 'Assets/Resources/ToSlice'
            var folderPath = "ToSlice";

            // 加载指定路径下的所有 Texture2D 资源
            var spriteSheets = Resources.LoadAll(folderPath, typeof(Texture2D));
            if (spriteSheets.Length == 0)
            {
                Debug.LogWarning($"在 'Assets/Resources/{folderPath}' 路径下没有找到任何图片资源。");
                return;
            }

            Debug.Log("发现 " + spriteSheets.Length + " 张图片, 开始处理...");

            foreach (var spriteSheetObj in spriteSheets)
            {
                var spriteSheet = spriteSheetObj as Texture2D;
                if (spriteSheet == null) continue;

                Debug.Log("正在处理: " + spriteSheet.name);

                var path = AssetDatabase.GetAssetPath(spriteSheet);
                var ti = AssetImporter.GetAtPath(path) as TextureImporter;

                if (ti == null) continue;

                // 设置导入器属性，确保图片可读且为多精灵模式
                ti.isReadable = true;
                ti.spriteImportMode = SpriteImportMode.Multiple;

                var newData = new List<SpriteMetaData>();

                // --- 修改核心区域 ---

                // 获取图片原始文件名
                var originalImageName = spriteSheet.name;
                // 初始化切片索引计数器
                var sliceIndex = 0;

                // 外层循环控制Y轴（行），从上到下
                for (var j = spriteSheet.height; j > 0; j -= sliceHeight)
                    // 内层循环控制X轴（列），从左到右
                for (var i = 0; i < spriteSheet.width; i += sliceWidth)
                {
                    var smd = new SpriteMetaData
                    {
                        pivot = new Vector2(0.5f, 0.5f), // 轴心点 (0.5, 0.5) 表示中心
                        alignment = (int)SpriteAlignment.Center, // 对齐方式
                        // 【关键修改】使用 "图片原名_索引" 格式来命名
                        name = $"{originalImageName}_{sliceIndex}",
                        // 定义切片在原始图片中的矩形区域
                        rect = new Rect(i, j - sliceHeight, sliceWidth, sliceHeight)
                    };

                    newData.Add(smd);
                    // 索引递增
                    sliceIndex++;
                }

                // 将新的切片数据应用到纹理导入器
                ti.spritesheet = newData.ToArray();

                // 强制重新导入资源，使更改生效
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }

            Debug.Log("所有图片切片完成!");
        }
    }
}