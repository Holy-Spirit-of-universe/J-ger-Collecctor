using Godot;

public partial class GameOver : Control
{
    [Export] public float QuitDelay = 8.0f;
    [Export] public bool QuitToMainMenuInsteadOfQuit = false;

    private Label _timerLabel;
    private float _timer;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        _timerLabel = GetNode<Label>("TimerLabel");
        _timer = QuitDelay;

        // Показываем курсор (если до этого был захвачен)
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public override void _Process(double delta)
    {
        _timer -= (float)delta;

        if (_timerLabel != null)
            _timerLabel.Text = $"Игра завершится через {Mathf.Max(0, Mathf.CeilToInt(_timer))}...";

        if (_timer <= 0.0f)
        {
            SetProcess(false);
			GetTree().Paused = false;
            GetTree().ReloadCurrentScene();
        }
    }
}