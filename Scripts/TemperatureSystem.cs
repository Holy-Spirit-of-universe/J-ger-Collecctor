using Godot;

public partial class TemperatureSystem : Node
{
    [Export] public float MaxTemp = 40.0f;
    [Export] public float MinTemp = 25.0f;
    [Export] public float StartTemp = 40.0f;
    [Export] public float DropInterval = 15.0f;
    [Export] public float DropAmount = 1.0f;
    [Export] public float ColorChangeTemp = 30.0f;
    [Export] public string GameOverScenePath = "res://Scenes/GameOver.tscn";

    private float _temperature;
    private float _dropTimer = 0.0f;
    private int _warmZoneCount = 0;
    private bool _isInWarmZone = false;
    private bool _gameOverTriggered = false;

    private ProgressBar _tempBar;
    private Label _tempLabel;

    public override void _Ready()
    {
        _temperature = StartTemp;

        _tempBar = GetNode<ProgressBar>("../Player/HUD/TempBar");
        _tempLabel = GetNode<Label>("../Player/HUD/TempBar/TempLabel");

        _tempBar.MinValue = MinTemp;
        _tempBar.MaxValue = MaxTemp;
        _tempBar.Value = _temperature;

        UpdateUI();
    }

    public override void _Process(double delta)
    {
        if (_gameOverTriggered) return;

        float dt = (float)delta;

        if (_isInWarmZone)
        {
            _temperature = MaxTemp;
            _dropTimer = 0.0f;
        }
        else
        {
            _dropTimer += dt;
            if (_dropTimer >= DropInterval)
            {
                _dropTimer -= DropInterval;
                _temperature = Mathf.Max(MinTemp, _temperature - DropAmount);
            }
        }

        UpdateUI();

        if (_temperature <= MinTemp && !_gameOverTriggered)
            TriggerGameOver();
    }

    private void UpdateUI()
    {
        if (_tempBar == null) return;

        _tempBar.Value = _temperature;
        if (_tempLabel != null)
            _tempLabel.Text = $"{Mathf.RoundToInt(_temperature)}°C";

        Color barColor = _temperature <= ColorChangeTemp
            ? new Color(0.5f, 0.75f, 1.0f)   // голубой
            : new Color(1.0f, 0.55f, 0.2f);  // оранжевый

        var style = _tempBar.GetThemeStylebox("fill") as StyleBoxFlat;
        if (style != null)
        {
            style.BgColor = barColor;
            _tempBar.AddThemeStyleboxOverride("fill", style);
        }
    }

    private void TriggerGameOver()
    {
        _gameOverTriggered = true;

        GetTree().Paused = true;

        var scene = GD.Load<PackedScene>(GameOverScenePath);
        var gameOver = scene.Instantiate<Control>();
        GetTree().Root.AddChild(gameOver);
    }

    public void EnterWarmZone()
    {
        _warmZoneCount++;
        _isInWarmZone = _warmZoneCount > 0;
    }

    public void ExitWarmZone()
    {
        _warmZoneCount = Mathf.Max(0, _warmZoneCount - 1);
        _isInWarmZone = _warmZoneCount > 0;
    }
}