using Godot;
using System;

public partial class AnimatedSprite2d : AnimatedSprite2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Play("default");
	}
}
