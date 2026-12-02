using Godot;
using System;

public partial class Zombie : CharacterBody2D
{
	int hp = 3;
	float speed = 150f;
	[Export]
	Player player;
	bool playerIsInSight = false;
	RayCast2D sightLine;
	Vector2 lastKnownPostion;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		lastKnownPostion = Vector2.Zero;
		sightLine = GetNode<RayCast2D>("SightLine");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		sightLine.TargetPosition = player.GlobalPosition - GlobalPosition;
		if(sightLine.IsColliding() && sightLine.GetCollider() is Player)
		{
			playerIsInSight = true;
			lastKnownPostion = player.GlobalPosition;
		} else
		{
			playerIsInSight = false;
		}
	}

    public override void _PhysicsProcess(double delta)
    {
		if(playerIsInSight){
			var direction = (player.GlobalPosition - GlobalPosition).Normalized();
			Velocity = direction*speed;
			MoveAndSlide();
		} else if(lastKnownPostion != Vector2.Zero)
		{
			var direction = (lastKnownPostion - GlobalPosition).Normalized();
			Velocity = direction*speed;
			MoveAndSlide();
		}
    }


	public void TakeDamage(int damage)
	{
		hp -= damage;
		if(hp <= 0)
		{
			CallDeferred("queue_free");
		}
	}

	public void OnSightEnterd(Node2D body)
	{
		if(body is Player)
		{
			sightLine.Enabled = true;
		}

	}

	public void OnSightExited(Node2D body)
	{
		if(body is Player)
		{
			sightLine.Enabled = false;	
		}
	}
}
