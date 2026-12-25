using Godot;

public partial class Ingredient : Node3D
{
    public enum IngredientType { Wormwood, Blueberry, LicoriceRoot }

    [Export] public IngredientType Type = IngredientType.Wormwood;
    [Export] public string PlayerGroup = "player";

    private Area3D _area;
    private bool _collected = false;

    public override void _Ready()
    {
        _area = GetNode<Area3D>("Area3D");
        _area.BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (_collected) return;
        if (!body.IsInGroup(PlayerGroup)) return;

        _collected = true;

        var manager = GetTree().Root.FindChild("IngredientManager", true, false) as IngredientManager;
        manager?.Collect(Type);

        QueueFree();
    }
}