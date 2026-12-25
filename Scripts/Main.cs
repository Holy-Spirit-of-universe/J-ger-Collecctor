using Godot;

public partial class Main : Node3D
{
    public override void _Ready()
    {
        GameManager.Instance.RegisterGameRoot(this);
    }
}