using Godot;
using System;

public partial class FireScriptAnimation : Node3D
{
	private AnimationPlayer _animPlayer;
	public override void _Ready()
	{
		_animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		_animPlayer.SpeedScale = 1.0f;
		_animPlayer.Play("Animation", -1, -1.0f, false);
	}

	public override void _Process(double delta)
	{
	}
}
