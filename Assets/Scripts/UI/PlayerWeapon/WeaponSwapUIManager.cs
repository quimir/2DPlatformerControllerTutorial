using System;
using System.Collections;
using Characters.Particle;
using Characters.Weapons.Data;
using DG.Tweening;
using ExTools;
using Manager;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UI.PlayerWeapon
{
    public class WeaponSwapUIManager : SingletonMonoBehaviour<WeaponSwapUIManager>
    {
        #region Events

        public event Action<int, WeaponData_SO> OnWeaponSwapped;
        public event Action OnSwapUIClosed;

        #endregion

        #region Fields: UI 元素引用

        [Header("核心UI面板")] [Tooltip("整个武器更换UI的根面板对象。 \n Hierarchy: WeaponSwapCanvas/MainPanel")] [SerializeField]
        private GameObject mainPanel;

        [Tooltip("覆盖全屏的半透明背景遮罩。 \n Hierarchy: WeaponSwapCanvas/MaskBG")] [SerializeField]
        private GameObject maskBG;

        [Header("武器卡片引用")]
        [Tooltip("用于显示【新拾取武器】信息的卡片UI。 \n Hierarchy: .../NewWeaponSection/NewWeaponCard")]
        [SerializeField]
        private WeaponInfoCard newWeaponCard;

        [Tooltip("用于显示【当前主手武器】信息的卡片UI。 \n Hierarchy: .../CurrentWeaponsSection/CurrentLeftWeaponCard")] [SerializeField]
        private WeaponInfoCard currentLeftWeaponCard;

        [Tooltip("用于显示【当前副手武器】信息的卡片UI。 \n Hierarchy: .../CurrentWeaponsSection/CurrentRightWeaponCard")]
        [SerializeField]
        private WeaponInfoCard currentRightWeaponCard;

        [Header("导航与指示器")] [SerializeField] private Button leftArrowButton;
        [SerializeField] private Button rightArrowButton;
        [SerializeField] private GameObject downwardArrow;

        [Header("动画与位置控制")]
        [Tooltip("新武器卡片的父容器，我们将移动这个容器来实现整体平移。 \n Hierarchy: MainPanel/NewWeaponSection")]
        [SerializeField]
        private RectTransform newWeaponSection;

        [Tooltip("动画缓动效果的持续时间。")] [SerializeField]
        private float tweenDuration = 0.2f;

        [Tooltip("确认交换时，武器卡片上下交换动画的持续时间。")] [SerializeField]
        private float swapAnimDuration = 0.3f;

        [Header("输入系统")] [SerializeField] private PlayerInput playerInput;

        #endregion

        #region Private State

        private WeaponData_SO pendingWeaponData;
        private GameObject sourcePickupObject;

        private enum SwapState
        {
            Choosing,
            ConfirmingLeft,
            ConfirmingRight
        }

        private SwapState currentState;
        private InputAction navigateAction, submitAction, cancelAction;
        private bool isAnimating = false;

        // --- 修正: 记录完整的初始状态以供还原 ---
        private Vector3 initialNewWeaponSectionPos;
        private Vector3 initialLeftCardPos; // 记录 transform.position 用于还原动画
        private Vector3 initialRightCardPos; // 记录 transform.position 用于还原动画
        private Vector3 initialNewCardPos;
        private Vector3 initialNewCardCenter, initialLeftCardCenter, initialRightCardCenter;
        private bool areInitialPositionsRecorded = false;

        #endregion

        #region Unity Lifecycle & UI Control

        protected override void OnAwake()
        {
            base.OnAwake();
            if (playerInput == null)
                playerInput = GameObject.FindWithTag("Player").GetComponent<PlayerInput>();
            leftArrowButton.onClick.AddListener(OnLeftArrowClicked);
            rightArrowButton.onClick.AddListener(OnRightArrowClicked);
        }

        private void Start()
        {
            mainPanel.SetActive(false);
            maskBG.SetActive(false);
        }

        public void OpenSwapUI(WeaponData_SO newWeapon, GameObject pickupObject)
        {
            if (isAnimating) return;
            Time.timeScale = 0f;
            pendingWeaponData = newWeapon;
            sourcePickupObject = pickupObject;

            newWeaponCard.Populate(newWeapon);
            currentLeftWeaponCard.Populate(PlayerWeaponManager.Instance.PrimaryWeaponData);
            currentRightWeaponCard.Populate(PlayerWeaponManager.Instance.SecondaryWeaponData);

            maskBG.SetActive(true);
            mainPanel.SetActive(true);
            Canvas.ForceUpdateCanvases();

            if (!areInitialPositionsRecorded)
            {
                initialNewWeaponSectionPos = newWeaponSection.position;
                // --- 修正: 额外记录 transform.position 用于动画后的状态还原 ---
                initialLeftCardPos = currentLeftWeaponCard.transform.position;
                initialRightCardPos = currentRightWeaponCard.transform.position;
                initialNewCardPos = newWeaponCard.transform.position;

                initialNewCardCenter = GetWorldCenter(newWeaponCard.GetComponent<RectTransform>());
                initialLeftCardCenter = GetWorldCenter(currentLeftWeaponCard.GetComponent<RectTransform>());
                initialRightCardCenter = GetWorldCenter(currentRightWeaponCard.GetComponent<RectTransform>());
                areInitialPositionsRecorded = true;
            }
            else
            {
                // 在重新打开前，确保所有可能被动画修改过的元素都已还原
                ResetAllPositionsToInitial();
            }

            ResetToChoosingState();
            BindInputActions();
        }

        public void CloseSwapUI()
        {
            UnbindInputActions();
            ResetAllPositionsToInitial(); // --- 修正: 调用统一的还原方法 ---
            mainPanel.SetActive(false);
            maskBG.SetActive(false);
            OnSwapUIClosed?.Invoke();
            Time.timeScale = 1f;
            isAnimating = false;
        }

        /// <summary>
        /// 统一的状态还原方法，确保UI在任何时候关闭或重新打开时都处于原始状态。
        /// </summary>
        private void ResetAllPositionsToInitial()
        {
            if (areInitialPositionsRecorded)
            {
                newWeaponSection.position = initialNewWeaponSectionPos;
                currentLeftWeaponCard.transform.position = initialLeftCardPos;
                currentRightWeaponCard.transform.position = initialRightCardPos;
                newWeaponCard.transform.position = initialNewCardPos;
                leftArrowButton.gameObject.SetActive(true);
                rightArrowButton.gameObject.SetActive(true);
                downwardArrow.SetActive(false);
            }
        }

        #endregion

        #region Input Handling

        // ... (这部分代码无需修改，保持原样) ...
        private void BindInputActions()
        {
            playerInput.SwitchCurrentActionMap("UI");
            navigateAction = playerInput.actions["Navigate"];
            submitAction = playerInput.actions["Submit"];
            cancelAction = playerInput.actions["Cancel"];

            navigateAction.performed += OnNavigate;
            submitAction.performed += OnSubmit;
            cancelAction.performed += OnCancel;
        }

        private void UnbindInputActions()
        {
            if (playerInput.currentActionMap.name != "UI") return;

            navigateAction.performed -= OnNavigate;
            submitAction.performed -= OnSubmit;
            cancelAction.performed -= OnCancel;
            playerInput.SwitchCurrentActionMap("Player");
        }

        private void OnNavigate(InputAction.CallbackContext context)
        {
            if (isAnimating) return;
            var x = context.ReadValue<Vector2>().x;
            if (Mathf.Abs(x) < 0.5f) return;

            if (x < 0) // 向左
            {
                if (currentState == SwapState.Choosing) SelectLeftWeapon();
                else if (currentState == SwapState.ConfirmingRight) ResetToChoosingState();
            }
            else // 向右
            {
                if (currentState == SwapState.Choosing) SelectRightWeapon();
                else if (currentState == SwapState.ConfirmingLeft) ResetToChoosingState();
            }
        }

        private void OnSubmit(InputAction.CallbackContext context)
        {
            ConfirmSwap();
        }

        private void OnCancel(InputAction.CallbackContext context)
        {
            if (isAnimating) return;
            if (currentState == SwapState.Choosing)
                CloseSwapUI();
            else
                ResetToChoosingState();
        }

        private void OnLeftArrowClicked()
        {
            if (isAnimating) return;
            if (currentState == SwapState.ConfirmingLeft)
                ConfirmSwap();
            else
                SelectLeftWeapon();
        }

        private void OnRightArrowClicked()
        {
            if (isAnimating) return;
            if (currentState == SwapState.ConfirmingRight)
                ConfirmSwap();
            else
                SelectRightWeapon();
        }

        #endregion

        #region State & Animation Logic

        private void ResetToChoosingState()
        {
            currentState = SwapState.Choosing;
            newWeaponSection.DOMove(initialNewWeaponSectionPos, tweenDuration).SetUpdate(true);
            downwardArrow.SetActive(false);
            EventSystem.current.SetSelectedGameObject(leftArrowButton.gameObject);
        }

        private void SelectLeftWeapon()
        {
            currentState = SwapState.ConfirmingLeft;
            var deltaX = initialLeftCardCenter.x - initialNewCardCenter.x;
            var targetPos = initialNewWeaponSectionPos + new Vector3(deltaX, 0, 0);
            newWeaponSection.DOMove(targetPos, tweenDuration).SetUpdate(true);
            
            downwardArrow.SetActive(true);

            Vector3 arrowPos = new Vector3(
                initialLeftCardCenter.x,
                (initialNewCardCenter.y + initialLeftCardCenter.y) / 2f,
                initialNewCardCenter.z
            );
            downwardArrow.transform.position = arrowPos;
            downwardArrow.transform.localScale = Vector3.one * 0.5f;
            downwardArrow.GetComponent<CanvasGroup>().alpha = 0;

            downwardArrow.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack).SetUpdate(true);
            downwardArrow.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).SetUpdate(true);

            EventSystem.current.SetSelectedGameObject(leftArrowButton.gameObject);
        }

        private void SelectRightWeapon()
        {
            currentState = SwapState.ConfirmingRight;
            var deltaX = initialRightCardCenter.x - initialNewCardCenter.x;
            var targetPos = initialNewWeaponSectionPos + new Vector3(deltaX, 0, 0);
            newWeaponSection.DOMove(targetPos, tweenDuration).SetUpdate(true);
            
            downwardArrow.SetActive(true);

            Vector3 arrowPos = new Vector3(
                initialRightCardCenter.x,
                (initialNewCardCenter.y + initialRightCardCenter.y) / 2f,
                initialNewCardCenter.z
            );
            downwardArrow.transform.position = arrowPos;

            EventSystem.current.SetSelectedGameObject(rightArrowButton.gameObject);
        }

        private Vector3 GetWorldCenter(RectTransform rectTransform)
        {
            var corners = new Vector3[4];
            rectTransform.GetWorldCorners(corners);
            return (corners[0] + corners[2]) * 0.5f;
        }

        #endregion

        #region Core Swap Logic

        private void ConfirmSwap()
        {
            if (isAnimating) return;
            if (currentState == SwapState.ConfirmingLeft)
                StartCoroutine(ExecuteSwapCoroutine(0));
            else if (currentState == SwapState.ConfirmingRight)
                StartCoroutine(ExecuteSwapCoroutine(1));
        }

        private IEnumerator ExecuteSwapCoroutine(int slotIndex)
        {
            isAnimating = true;

            var oldWeaponCard = slotIndex == 0 ? currentLeftWeaponCard : currentRightWeaponCard;

            // --- 修正: 使用基于“相对位移向量”的对称动画 ---
            // 1. 获取两个卡片当前的真实世界中心
            var newCardCurrentCenter = GetWorldCenter(newWeaponCard.GetComponent<RectTransform>());
            var oldCardCurrentCenter = GetWorldCenter(oldWeaponCard.GetComponent<RectTransform>());

            // 2. 计算从新卡片中心到旧卡片中心的位移向量
            var delta = oldCardCurrentCenter - newCardCurrentCenter;

            // 3. 让新卡片移动 delta 向量，旧卡片移动 -delta 向量，实现完美对称交换
            newWeaponCard.transform.DOBlendableMoveBy(delta, swapAnimDuration).SetEase(Ease.OutCubic).SetUpdate(true);
            oldWeaponCard.transform.DOBlendableMoveBy(-delta, swapAnimDuration).SetEase(Ease.OutCubic).SetUpdate(true);

            // 等待动画（只需要等一个，因为它们同时开始，时长相同）
            yield return new WaitForSecondsRealtime(swapAnimDuration);

            // 4. 执行逻辑交换
            var oldWeaponData = PlayerWeaponManager.Instance.EquipWeapon(pendingWeaponData, slotIndex);
            if (oldWeaponData) PlayerWeaponManager.Instance.DropWeapon(oldWeaponData);
            if (sourcePickupObject)
            {
                var pooled_effect = sourcePickupObject.GetComponent<PooledEffect>();
                if (pooled_effect && pooled_effect.OriginPrefab)
                {
                    GameObjectInstanceManager.Instance.ReturnGameObjectInstance(pooled_effect.OriginPrefab,sourcePickupObject);
                }
                else
                {
                    // 如果由于某种原因它不是一个池化对象（作为备用方案），则直接销毁
                    Debug.LogWarning($"The object '{sourcePickupObject.name}' is not a pooled object. Destroying it directly.");
                    Destroy(sourcePickupObject);
                }
            }

            OnWeaponSwapped?.Invoke(slotIndex, pendingWeaponData);
            yield return new WaitForSecondsRealtime(0.3f);
            CloseSwapUI();
        }

        #endregion
    }
}