using Godot;
using System;

public partial class Player : CharacterBody2D {
	
	// enum for the different player states
	public enum PlayerState {
		Idle,
		Run,
		Jump,
		Fall,
		Death
	}
	private AnimatedSprite2D anim;
	private bool _isDying;

	// state resolver
	private PlayerState ResolveState() {
		return (IsOnFloor(), Velocity.Y, Mathf.Abs(Velocity.X)) 
		switch {
			(false, < 0, _) => PlayerState.Jump,
			(false, >= 0, _) => PlayerState.Fall,
			(true, _, > 10) => PlayerState.Run,
			_ => PlayerState.Idle
		};
	}

	public const float Speed = 105.0f;
	public const float JumpVelocity = -315.0f;

	public override void _Ready()
	{
		_spawnPosition = Position;
		anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		anim.AnimationFinished += OnAnimationFinished;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_isDying)
		{
			Velocity = Vector2.Zero;
			return;
		}

		Vector2 velocity = Velocity;

		// Gravity
		if (!IsOnFloor())
			velocity += GetGravity() * (float)delta;

		// Movement
		float direction = Input.GetAxis("move_left", "move_right");
		velocity.X = direction != 0
			? direction * Speed
			: Mathf.MoveToward(velocity.X, 0, Speed);

		// Jump
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
			velocity.Y = JumpVelocity;

		Velocity = velocity;
		MoveAndSlide();

		// Only default and death animations are currently supplied in the scene.
		// Keep the gameplay state calculation ready for distinct idle/run/jump/fall art.
		var state = ResolveState();
		if (state != PlayerState.Death)
			anim.Play("default");
	}
	private Vector2 _spawnPosition;

	public void Die()
	{
		if (_isDying)
			return;

		_isDying = true;
		Velocity = Vector2.Zero;
		anim.Play("death");
	}

	private void OnAnimationFinished()
	{
		if (anim.Animation == "death")
		{
			ResetPlayer();
			_isDying = false;
			anim.Play("default");
		}
	}

	public void ResetPlayer()
	{
		Position = _spawnPosition;
		Velocity = Vector2.Zero;
	}
}
