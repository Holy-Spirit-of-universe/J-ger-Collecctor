using Godot;

public partial class DoorTeleport : Area3D
{
    [Export] public NodePath InsidePointPath;
    [Export] public NodePath OutsidePointPath;
    [Export] public string PlayerGroup = "player";

    private Node3D _insidePoint;
    private Node3D _outsidePoint;

    public override void _Ready()
    {
        _insidePoint = GetNode<Node3D>(InsidePointPath);
        _outsidePoint = GetNode<Node3D>(OutsidePointPath);
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (!body.IsInGroup(PlayerGroup))
            return;

        // Определяем, с какой стороны персонаж: сравниваем Z-координату
        // (предполагаем, что дверь ориентирована по оси Z; при другой ориентации
        // замените ось на X или используйте локальные координаты)
        float doorZ = GlobalPosition.Z;
        float playerZ = body.GlobalPosition.Z;

        Node3D target;
        if (playerZ < doorZ)
            target = _outsidePoint; // персонаж снаружи → внутрь
        else
            target = _insidePoint;  // персонаж внутри → наружу

        if (target == null)
            return;

        body.GlobalPosition = target.GlobalPosition;

        if (body is CharacterBody3D cb)
            cb.Velocity = Vector3.Zero;
    }
}