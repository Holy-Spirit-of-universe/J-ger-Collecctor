using Godot;

public partial class MainMenu : Control
{
    public override void _Ready()
    {
        GetNode<Button>("Button").Pressed += () => GameManager.Instance.CloseMainMenu();
        GetNode<Button>("Button2").Pressed += () => GetTree().Quit();
        GetNode<Button>("Button3").Pressed += () => OnNewGame();
        GetNode<Button>("Button4").Pressed += () => GameManager.Instance.OpenSettings();

        ProcessMode = ProcessModeEnum.Always;
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    private void OnNewGame()
    {
        // Если «новая игра» должна перезапустить Main:
        GameManager.Instance.CloseMainMenu();
        GetTree().ReloadCurrentScene();
    }
}