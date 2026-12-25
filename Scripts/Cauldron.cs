using Godot;

public partial class Cauldron : Node3D
{
    [Export] public string PlayerGroup = "player";
    [Export] public string GoodEndingScenePath = "res://Scenes/good_ending.tscn";

    private Area3D _area;
    private bool _playerInside = false;
    private bool _endingTriggered = false;

    public override void _Ready()
    {
        _area = GetNode<Area3D>("Area3D");
        _area.BodyEntered += OnBodyEntered;
        _area.BodyExited += OnBodyExited;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (body.IsInGroup(PlayerGroup))
            _playerInside = true;
    }

    private void OnBodyExited(Node3D body)
    {
        if (body.IsInGroup(PlayerGroup))
            _playerInside = false;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_endingTriggered) return;
        if (!_playerInside) return;
        if (!@event.IsActionPressed("interact")) return;

        var manager = GetTree().Root.FindChild("IngredientManager", true, false) as IngredientManager;
        if (manager == null || !manager.HasAllIngredients())
        {
            GD.Print("Не все ингредиенты собраны!");
            return;
        }

        _endingTriggered = true;
        GetTree().Paused = false;
        GetTree().ChangeSceneToFile(GoodEndingScenePath);
    }
}