using Godot;

public partial class Player : CharacterBody3D
{
    public enum CameraMode { FirstPerson, ThirdPerson }

    // ========== Параметры движения ==========
    [Export] public float WalkSpeed = 30.0f;
    [Export] public float JumpVelocity = 6.5f;
    [Export] public float Gravity = 9.8f;
    [Export] public float MouseSensitivity = 0.003f;
    [Export] public float TiltLimit = 85.0f;

    // ========== Ссылки на узлы ==========
    private Camera3D _firstPersonCamera;
    private Camera3D _thirdPersonCamera;
    private SpringArm3D _springArm;
    private AnimationPlayer _animPlayer;
    private Node3D _modelRoot;

    // ========== Состояние ==========
    private float _cameraPitch = 0.0f;
    private Vector3 _moveDirection = Vector3.Zero;
    public CameraMode CurrentCameraMode { get; private set; } = CameraMode.FirstPerson;

    public override void _Ready()
    {
        // Камеры и SpringArm
        _firstPersonCamera = GetNode<Camera3D>("Camera3D");
        _springArm = GetNode<SpringArm3D>("SpringArm3D");
        _thirdPersonCamera = GetNode<Camera3D>("SpringArm3D/Camera3D");

        // Модель и анимации
        _modelRoot = FindChild("anime_girl") as Node3D;
        _animPlayer = FindChild("AnimationPlayer") as AnimationPlayer;

        if (_animPlayer == null)
            GD.PrintErr("AnimationPlayer не найден в anime_girl!");

        if (_modelRoot == null)
            GD.PrintErr("Модель anime_girl не найдена!");

        // Модель на слой 2
        if (_modelRoot != null)
            SetModelLayer(_modelRoot, 2);

        // CullMask камер
        _firstPersonCamera.CullMask = 1;
        _thirdPersonCamera.CullMask = 1 | 2;

        // Захват мыши
        Input.MouseMode = Input.MouseModeEnum.Captured;

        // Начальный pitch для 1-го лица
        _cameraPitch = _firstPersonCamera.Rotation.X;

        // Применить сохранённый режим из GameManager
        if (GameManager.Instance != null)
        {
            CurrentCameraMode = GameManager.Instance.CameraMode == GameManager.CameraModeEnum.ThirdPerson
                ? CameraMode.ThirdPerson
                : CameraMode.FirstPerson;
        }
        SetCameraMode(CurrentCameraMode, false);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // Пауза по Esc
        if (@event.IsActionPressed("pause"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.TogglePause();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventMouseMotion mouseMotion && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            if (CurrentCameraMode == CameraMode.FirstPerson)
            {
                // 1-е лицо: pitch камеры, yaw тела
                _cameraPitch -= mouseMotion.Relative.Y * MouseSensitivity;
                float tiltRad = Mathf.DegToRad(TiltLimit);
                _cameraPitch = Mathf.Clamp(_cameraPitch, -tiltRad, tiltRad);

                Vector3 camRot = _firstPersonCamera.Rotation;
                camRot.X = _cameraPitch;
                _firstPersonCamera.Rotation = camRot;

                RotateY(-mouseMotion.Relative.X * MouseSensitivity);
            }
            else
            {
                // 3-е лицо:
                // Yaw (Y) — поворот Player, модель и SpringArm поворачиваются по Y вместе с ним
                RotateY(-mouseMotion.Relative.X * MouseSensitivity);

                // Pitch (X) — только SpringArm (камера наклоняется вверх/вниз)
                Vector3 armRot = _springArm.Rotation;
                float tiltRad = Mathf.DegToRad(TiltLimit);
                armRot.X -= mouseMotion.Relative.Y * MouseSensitivity;
                armRot.X = Mathf.Clamp(armRot.X, -tiltRad, tiltRad);
                _springArm.Rotation = armRot;

                // Модель по X не вращаем — только Y (через Player)
            }
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        Vector3 velocity = Velocity;

        // Гравитация
        if (!IsOnFloor())
            velocity.Y -= Gravity * dt;

        // Прыжок
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            velocity.Y = JumpVelocity;
            PlayAnimation("jump");
        }

        // Ввод направления
        Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
        Vector3 localDir = new Vector3(inputDir.X, 0, inputDir.Y);

        // Базис для движения: в 1-м лице — тело, в 3-м — SpringArm (камера)
        Vector3 worldDir = (Transform.Basis * localDir).Normalized();

        // Скорость
        if (worldDir != Vector3.Zero)
        {
            velocity.X = worldDir.X * WalkSpeed;
            velocity.Z = worldDir.Z * WalkSpeed;
            _moveDirection = localDir;
        }
        else
        {
            velocity.X = Mathf.MoveToward(velocity.X, 0, WalkSpeed);
            velocity.Z = Mathf.MoveToward(velocity.Z, 0, WalkSpeed);
            _moveDirection = Vector3.Zero;
        }

        Velocity = velocity;
        MoveAndSlide();

        UpdateAnimations();
    }

    private void UpdateAnimations()
    {
        if (_animPlayer == null) return;

        bool isMoving = Velocity.Length() > 0.1f && IsOnFloor();
        bool isJumping = !IsOnFloor();

        if (isJumping) return;

        if (!isMoving)
        {
            PlayAnimation("idle");
            return;
        }

        float x = _moveDirection.X;
        float z = _moveDirection.Z;

        bool isDiagonal = Mathf.Abs(x) > 0.1f && Mathf.Abs(z) > 0.1f;

        if (isDiagonal)
        {
            if (x > 0)
                PlayAnimation("walk_left");
            else
                PlayAnimation("walk_right");
        }
        else if (Mathf.Abs(z) > Mathf.Abs(x))
        {
            if (z < 0)
                PlayAnimation("walk_backward");
            else
                PlayAnimation("walk_forward");
        }
        else
        {
            if (x > 0)
                PlayAnimation("walk_left");
            else
                PlayAnimation("walk_right");
        }
    }

    private void PlayAnimation(string animName)
    {
        if (_animPlayer == null) return;
        if (!_animPlayer.HasAnimation(animName)) return;

        if (_animPlayer.CurrentAnimation != animName)
            _animPlayer.Play(animName);
    }

    public void SetCameraMode(CameraMode mode, bool updateGameManager = true)
    {
        CurrentCameraMode = mode;

        if (mode == CameraMode.FirstPerson)
        {
            _firstPersonCamera.Current = true;
            _springArm.Visible = false;
            if (_modelRoot != null)
                SetModelVisible(_modelRoot, false);
        }
        else
        {
            _thirdPersonCamera.Current = true;
            _springArm.Visible = true;
            if (_modelRoot != null)
                SetModelVisible(_modelRoot, true);
        }

        if (updateGameManager && GameManager.Instance != null)
        {
            GameManager.Instance.CameraMode = mode == CameraMode.ThirdPerson
                ? GameManager.CameraModeEnum.ThirdPerson
                : GameManager.CameraModeEnum.FirstPerson;
        }
    }

    private void SetModelLayer(Node root, uint layer)
    {
        if (root is VisualInstance3D vi)
            vi.Layers = layer;

        foreach (Node child in root.GetChildren())
            SetModelLayer(child, layer);
    }

    private void SetModelVisible(Node root, bool visible)
    {
        if (root is VisualInstance3D vi)
            vi.Visible = visible;

        foreach (Node child in root.GetChildren())
            SetModelVisible(child, visible);
    }
}