using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Presentation.View
{
    /// <summary>
    /// 回転で操作する軸の種類
    /// </summary>
    public enum RotateAxisMode
    {
        Yaw,    // Y軸回転のみ（水平方向の首振り）
        Pitch,  // X軸回転のみ（上下の見下ろし角度）
        Both    // ドラッグ方向のX成分でYaw、Y成分でPitchを同時に制御
    }

    /// <summary>
    /// 汎用RTSカメラコントローラー
    /// XZ平面移動 / ズーム / 回転(Yaw・Pitch切替可能) / スクリーンエッジスクロール
    /// すべての機能は個別にオン/オフ可能
    ///
    /// [操作方法まとめ]
    /// ・移動        : WASD / 矢印キー
    /// ・エッジスクロール : マウスカーソルを画面端に移動
    /// ・ズーム      : マウスホイール
    /// ・回転        : 指定したマウスボタンを押しながらドラッグ
    /// </summary>
    [RequireComponent(typeof(UnityEngine.Camera))]
    public sealed class CameraMover : MonoBehaviour
    {
        // =============================================
        // Inspector
        // =============================================

        [Header("Initial Transform")]
        [SerializeField] private Vector3 _initialPosition = new Vector3(0f, 10f, -5f);
        [SerializeField] private Vector3 _initialRotation = new Vector3(45f, 0f, 0f);

        // --- Move ---
        // 操作方法: WASD または矢印キーでXZ平面を移動
        [Header("Move")]
        [SerializeField] private bool _enableKeyboardMove = true;
        [SerializeField] private float _moveSpeed = 10f;
        [SerializeField] private float _moveSmoothTime = 0.15f;

        [Header("Move Bounds XZ (XY座標をXZ座標に転用している)")]
        [SerializeField] private bool _enableMoveBounds = true;
        [SerializeField] private Vector2 _boundsMin = new Vector2(-50f, -50f); // X, Z
        [SerializeField] private Vector2 _boundsMax = new Vector2( 50f,  50f); // X, Z

        // --- Edge Scroll ---
        // 操作方法: マウスカーソルを画面の端に持っていくとカメラがその方向へ移動する
        [Header("Edge Scroll")]
        [SerializeField] private bool _enableEdgeScroll = true;
        [SerializeField] private float _edgeScrollSpeed = 8f;
        [SerializeField] [Range(0f, 0.1f)] private float _edgeThreshold = 0.02f; // 画面幅に対する割合

        // --- Zoom ---
        // 操作方法: マウスホイールを回転させて距離(Y座標)を変更する
        [Header("Zoom")]
        [SerializeField] private bool _enableZoom = true;
        [SerializeField] private float _zoomSpeed = 5f;
        [SerializeField] private float _zoomSmoothTime = 0.2f;
        [SerializeField] private float _zoomMin = 3f;
        [SerializeField] private float _zoomMax = 30f;

        // --- Rotate ---
        // 操作方法: _rotateMouseButton で指定したボタンを押しながらドラッグして回転
        //   RotateAxisMode.Yaw   : ドラッグのX成分のみを使用しY軸(水平)回転
        //   RotateAxisMode.Pitch : ドラッグのY成分のみを使用しX軸(上下)回転
        //   RotateAxisMode.Both  : ドラッグのX成分でYaw、Y成分でPitchを同時に操作
        [Header("Rotate")]
        [SerializeField] private bool _enableRotate = true;
        [SerializeField] private RotateAxisMode _rotateAxisMode = RotateAxisMode.Yaw;
        [SerializeField] private float _rotateSpeed = 100f;
        [SerializeField] private float _rotateSmoothTime = 0.1f;
        [SerializeField] private int _rotateMouseButton = 1; // 0=Left 1=Right 2=Middle

        [Header("Rotate Limit - Yaw (Y軸)")]
        [SerializeField] private bool _enableYawLimit = false;
        [SerializeField] private float _yawMin = -180f;
        [SerializeField] private float _yawMax = 180f;

        [Header("Rotate Limit - Pitch (X軸)")]
        [SerializeField] private bool _enablePitchLimit = true;
        [SerializeField] private float _pitchMin = 10f;
        [SerializeField] private float _pitchMax = 80f;

        // =============================================
        // Internal state
        // =============================================

        // Move
        private Vector3 _targetPosition;
        private Vector3 _moveVelocity;

        // Zoom (Y座標で管理)
        private float _targetZoom;
        private float _zoomVelocity;

        // Rotate
        private float _targetYaw;
        private float _yawVelocity;
        private float _targetPitch;
        private float _pitchVelocity;

        // Input
        private InputAction _moveAction;
        private InputAction _scrollAction;
        private InputAction _rotateDragAction;
        private InputAction _mousePositionAction;
        private InputAction _mouseDeltaAction;

        // =============================================
        // Unity lifecycle
        // =============================================

        private void Awake()
        {
            SetupInputActions();
        }

        private void OnEnable()
        {
            _moveAction.Enable();
            _scrollAction.Enable();
            _rotateDragAction.Enable();
            _mousePositionAction.Enable();
            _mouseDeltaAction.Enable();
        }

        private void OnDisable()
        {
            _moveAction.Disable();
            _scrollAction.Disable();
            _rotateDragAction.Disable();
            _mousePositionAction.Disable();
            _mouseDeltaAction.Disable();
        }

        private void Start()
        {
            transform.position = _initialPosition;
            transform.rotation = Quaternion.Euler(_initialRotation);

            _targetPosition = _initialPosition;
            _targetZoom     = _initialPosition.y;
            _targetYaw      = _initialRotation.y;
            _targetPitch    = _initialRotation.x;
        }

        private void Update()
        {
            HandleKeyboardMove();
            HandleEdgeScroll();
            HandleZoom();
            HandleRotate();
            ApplyTransform();
        }

        private void OnDestroy()
        {
            _moveAction.Dispose();
            _scrollAction.Dispose();
            _rotateDragAction.Dispose();
            _mousePositionAction.Dispose();
            _mouseDeltaAction.Dispose();
        }

        // =============================================
        // Input setup
        // =============================================

        private void SetupInputActions()
        {
            // WASD / 矢印キー
            _moveAction = new InputAction("Move", InputActionType.Value, binding: "<Keyboard>/w")
            {
                expectedControlType = "Vector2"
            };
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up",    "<Keyboard>/w")
                .With("Down",  "<Keyboard>/s")
                .With("Left",  "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up",    "<Keyboard>/upArrow")
                .With("Down",  "<Keyboard>/downArrow")
                .With("Left",  "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");

            // スクロール
            _scrollAction = new InputAction("Scroll", InputActionType.PassThrough,
                binding: "<Mouse>/scroll");

            // ドラッグ判定（ボタン押下）
            string dragButton = _rotateMouseButton switch
            {
                0 => "<Mouse>/leftButton",
                2 => "<Mouse>/middleButton",
                _ => "<Mouse>/rightButton",
            };
            _rotateDragAction = new InputAction("RotateDrag", InputActionType.Button,
                binding: dragButton);

            // マウス座標・デルタ
            _mousePositionAction = new InputAction("MousePosition", InputActionType.PassThrough,
                binding: "<Mouse>/position");
            _mouseDeltaAction = new InputAction("MouseDelta", InputActionType.PassThrough,
                binding: "<Mouse>/delta");
        }

        // =============================================
        // Handlers
        // =============================================

        // 操作方法: WASD / 矢印キー押下でカメラの向いている水平方向に移動
        private void HandleKeyboardMove()
        {
            if (!_enableKeyboardMove) return;

            var input = _moveAction.ReadValue<Vector2>();
            if (input == Vector2.zero) return;

            // ワールド座標基準の水平移動（Y軸回転のみ考慮、Pitch は無視）
            var forward = Quaternion.Euler(0f, _targetYaw, 0f) * Vector3.forward;
            var right   = Quaternion.Euler(0f, _targetYaw, 0f) * Vector3.right;

            _targetPosition += (forward * input.y + right * input.x)
                               * (_moveSpeed * Time.deltaTime);

            ClampTargetPosition();
        }

        // 操作方法: マウスカーソルを画面端(上下左右)に近づけるとその方向へ移動
        private void HandleEdgeScroll()
        {
            if (!_enableEdgeScroll) return;

            var mousePos = _mousePositionAction.ReadValue<Vector2>();
            float w = Screen.width;
            float h = Screen.height;
            float threshold = _edgeThreshold;

            var dir = Vector2.zero;
            if (mousePos.x < w * threshold)        dir.x = -1f;
            else if (mousePos.x > w * (1f - threshold)) dir.x =  1f;
            if (mousePos.y < h * threshold)        dir.y = -1f;
            else if (mousePos.y > h * (1f - threshold)) dir.y =  1f;

            if (dir == Vector2.zero) return;

            var forward = Quaternion.Euler(0f, _targetYaw, 0f) * Vector3.forward;
            var right   = Quaternion.Euler(0f, _targetYaw, 0f) * Vector3.right;

            _targetPosition += (forward * dir.y + right * dir.x)
                               * (_edgeScrollSpeed * Time.deltaTime);

            ClampTargetPosition();
        }

        // 操作方法: マウスホイールを上下に回してズームイン・ズームアウト
        private void HandleZoom()
        {
            if (!_enableZoom) return;

            var scroll = _scrollAction.ReadValue<Vector2>();
            if (scroll.y == 0f) return;

            _targetZoom -= scroll.y * _zoomSpeed * Time.deltaTime;
            _targetZoom  = Mathf.Clamp(_targetZoom, _zoomMin, _zoomMax);
        }

        // 操作方法: _rotateMouseButton で指定したボタンを押しながらドラッグして回転
        //   Yaw   : ドラッグのX成分だけを使ってY軸回転（左右に振り向く）
        //   Pitch : ドラッグのY成分だけを使ってX軸回転（見下ろし角度を変える）
        //   Both  : ドラッグのX成分でYaw、Y成分でPitchを同時に操作
        private void HandleRotate()
        {
            if (!_enableRotate) return;
            if (!_rotateDragAction.IsPressed()) return;

            var delta = _mouseDeltaAction.ReadValue<Vector2>();
            if (delta == Vector2.zero) return;

            switch (_rotateAxisMode)
            {
                case RotateAxisMode.Yaw:
                    _targetYaw += delta.x * _rotateSpeed * Time.deltaTime;
                    break;

                case RotateAxisMode.Pitch:
                    // 上にドラッグ(delta.y > 0)で見上げる方向(Pitch減少)になるよう反転
                    _targetPitch -= delta.y * _rotateSpeed * Time.deltaTime;
                    break;

                case RotateAxisMode.Both:
                    _targetYaw   += delta.x * _rotateSpeed * Time.deltaTime;
                    _targetPitch -= delta.y * _rotateSpeed * Time.deltaTime;
                    break;
            }

            ClampRotation();
        }

        // =============================================
        // Apply (SmoothDamp)
        // =============================================

        private void ApplyTransform()
        {
            // Position (XZ)
            var currentPos = transform.position;
            var smoothedPos = Vector3.SmoothDamp(
                currentPos,
                new Vector3(_targetPosition.x, _targetZoom, _targetPosition.z),
                ref _moveVelocity,
                _moveSmoothTime);

            // Zoom (Y)
            float smoothedY = Mathf.SmoothDamp(
                currentPos.y,
                _targetZoom,
                ref _zoomVelocity,
                _zoomSmoothTime);

            transform.position = new Vector3(smoothedPos.x, smoothedY, smoothedPos.z);

            // Pitch (X)
            float currentPitch = transform.eulerAngles.x;
            float smoothedPitch = Mathf.SmoothDampAngle(
                currentPitch,
                _targetPitch,
                ref _pitchVelocity,
                _rotateSmoothTime);

            // Yaw (Y)
            float currentYaw = transform.eulerAngles.y;
            float smoothedYaw = Mathf.SmoothDampAngle(
                currentYaw,
                _targetYaw,
                ref _yawVelocity,
                _rotateSmoothTime);

            transform.rotation = Quaternion.Euler(smoothedPitch, smoothedYaw, 0f);
        }

        // =============================================
        // Utility
        // =============================================

        private void ClampTargetPosition()
        {
            if (!_enableMoveBounds) return;

            _targetPosition.x = Mathf.Clamp(_targetPosition.x, _boundsMin.x, _boundsMax.x);
            _targetPosition.z = Mathf.Clamp(_targetPosition.z, _boundsMin.y, _boundsMax.y);
        }

        /// <summary>Yaw / Pitch それぞれの制限をターゲット値に適用する</summary>
        private void ClampRotation()
        {
            if (_enableYawLimit)
            {
                _targetYaw = Mathf.Clamp(_targetYaw, _yawMin, _yawMax);
            }

            if (_enablePitchLimit)
            {
                _targetPitch = Mathf.Clamp(_targetPitch, _pitchMin, _pitchMax);
            }
        }

        /// <summary>外部からカメラ位置を即時リセットする</summary>
        public void ResetToInitial()
        {
            transform.position = _initialPosition;
            transform.rotation = Quaternion.Euler(_initialRotation);

            _targetPosition = _initialPosition;
            _targetZoom     = _initialPosition.y;
            _targetYaw      = _initialRotation.y;
            _targetPitch    = _initialRotation.x;

            _moveVelocity  = Vector3.zero;
            _zoomVelocity  = 0f;
            _yawVelocity   = 0f;
            _pitchVelocity = 0f;
        }

        /// <summary>外部から注目点にカメラを移動させる（Y座標は無視）</summary>
        public void FocusOn(Vector3 worldPoint)
        {
            _targetPosition = new Vector3(worldPoint.x, _targetPosition.y, worldPoint.z);
            ClampTargetPosition();
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!_enableMoveBounds) return;

            Gizmos.color = new Color(0f, 1f, 0.5f, 0.4f);
            var center = new Vector3(
                (_boundsMin.x + _boundsMax.x) * 0.5f,
                0f,
                (_boundsMin.y + _boundsMax.y) * 0.5f);
            var size = new Vector3(
                _boundsMax.x - _boundsMin.x,
                0.1f,
                _boundsMax.y - _boundsMin.y);
            Gizmos.DrawCube(center, size);
            Gizmos.color = new Color(0f, 1f, 0.5f, 1f);
            Gizmos.DrawWireCube(center, size);
        }
#endif
    }
}