using Godot;
using System;

public partial class Zombie : CharacterBody2D
{
	int hp = 3;
	float speed = 150f;
	[Export]
	Player player;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		var direction = (player.GlobalPosition - GlobalPosition).Normalized();
		Velocity = direction*speed;
		MoveAndSlide();
	}

	public void TakeDamage(int damage)
	{
		hp -= damage;
		if(hp <= 0)
		{
			CallDeferred("queue_free");
		}
	}
}
