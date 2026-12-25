using Godot;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    public enum CameraModeEnum { FirstPerson, ThirdPerson }
    public CameraModeEnum CameraMode { get; set; } = CameraModeEnum.FirstPerson;

    private Control _pauseLayer;
    private Control _mainMenuLayer;
    private Control _settingsLayer;
    private Node _gameRoot;

    public override void _Ready()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
    }

    public void RegisterGameRoot(Node root)
    {
        _gameRoot = root;
    }

    public void TogglePause()
    {
        if (_pauseLayer != null)
            ClosePause();
        else
            OpenPause();
    }

    public void OpenPause()
    {
        if (_pauseLayer != null) return;

        var scene = GD.Load<PackedScene>("res://Scenes/pause.tscn");
        _pauseLayer = scene.Instantiate<Control>();
        GetTree().Root.AddChild(_pauseLayer);

        GetTree().Paused = true;
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void ClosePause()
    {
        if (_pauseLayer == null) return;

        _pauseLayer.QueueFree();
        _pauseLayer = null;

        GetTree().Paused = false;
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public void OpenMainMenu()
    {
        if (_mainMenuLayer != null) return;

        SetRootVisible(false);
        if (_gameRoot != null)
            _gameRoot.ProcessMode = ProcessModeEnum.Disabled;

        ClosePause();

        var scene = GD.Load<PackedScene>("res://Scenes/main_menu.tscn");
        _mainMenuLayer = scene.Instantiate<Control>();
        GetTree().Root.AddChild(_mainMenuLayer);

        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void CloseMainMenu()
    {
        if (_mainMenuLayer == null) return;

        _mainMenuLayer.QueueFree();
        _mainMenuLayer = null;

        SetRootVisible(true);
        if (_gameRoot != null)
            _gameRoot.ProcessMode = ProcessModeEnum.Inherit;

        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public void OpenSettings()
    {
        if (_settingsLayer != null) return;

        var scene = GD.Load<PackedScene>("res://Scenes/settings.tscn");
        _settingsLayer = scene.Instantiate<Control>();
        GetTree().Root.AddChild(_settingsLayer);

        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void CloseSettings()
    {
        if (_settingsLayer == null) return;

        _settingsLayer.QueueFree();
        _settingsLayer = null;
    }

    public void SetCameraMode(CameraModeEnum mode)
    {
        CameraMode = mode;

        // Найти игрока в дереве и применить режим
        var player = GetTree().Root.FindChild("Player", true, false) as Player;
        if (player != null)
        {
            player.SetCameraMode(
                mode == CameraModeEnum.ThirdPerson
                    ? Player.CameraMode.ThirdPerson
                    : Player.CameraMode.FirstPerson,
                false
            );
        }
    }

    private void SetRootVisible(bool visible)
    {
        if (_gameRoot == null) return;

        if (_gameRoot is Node3D n3d)
            n3d.Visible = visible;
        else if (_gameRoot is CanvasItem ci)
            ci.Visible = visible;
        else if (_gameRoot is CanvasLayer cl)
            cl.Visible = visible;
    }
}