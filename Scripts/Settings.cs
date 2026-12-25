using Godot;

public partial class Settings : Control
{
    private CheckButton _cameraModeToggle;
    private Button _backButton;

    public override void _Ready()
    {
        _cameraModeToggle = GetNode<CheckButton>("CameraModeToggle");
        _backButton = GetNode<Button>("BackButton");

        // Устанавливаем начальное состояние тумблера по текущему режиму
        _cameraModeToggle.ButtonPressed =
            GameManager.Instance.CameraMode == GameManager.CameraModeEnum.ThirdPerson;

        _cameraModeToggle.Toggled += OnCameraModeToggled;
        _backButton.Pressed += OnBackPressed;
    }

    private void OnCameraModeToggled(bool pressed)
    {
        GameManager.Instance.SetCameraMode(
            pressed ? GameManager.CameraModeEnum.ThirdPerson
                    : GameManager.CameraModeEnum.FirstPerson
        );
    }

    private void OnBackPressed()
    {
        GameManager.Instance.CloseSettings();
    }
}