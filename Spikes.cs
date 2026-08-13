using Godot;
using System;

public partial class Spikes : Area2D
{
    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D Body)
    {
        if (Body is Player player)
        {
            player.Die();
        }
    }
}
