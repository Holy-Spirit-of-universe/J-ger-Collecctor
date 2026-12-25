using Godot;

public partial class WarmZone : Area3D
{
    [Export] public string PlayerGroup = "player";
    [Export] public NodePath TempSystemPath;

    private TemperatureSystem _tempSystem;

    public override void _Ready()
    {
        _tempSystem = GetNode<TemperatureSystem>(TempSystemPath);
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (body.IsInGroup(PlayerGroup) && _tempSystem != null)
            _tempSystem.EnterWarmZone();
    }

    private void OnBodyExited(Node3D body)
    {
        if (body.IsInGroup(PlayerGroup) && _tempSystem != null)
            _tempSystem.ExitWarmZone();
    }
}