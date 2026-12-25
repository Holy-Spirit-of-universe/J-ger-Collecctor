using Godot;

public partial class Pause : Control
{
    public override void _Ready()
    {
        GetNode<Button>("Continue").Pressed += () => GameManager.Instance.ClosePause();
        GetNode<Button>("To_main_menu").Pressed += () => GameManager.Instance.OpenMainMenu();
        GetNode<Button>("Exit").Pressed += () => GetTree().Quit();

        ProcessMode = ProcessModeEnum.Always;
    }
}