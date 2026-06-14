using Godot;
using System;

public partial class Player : CharacterBody3D
{
	
	[Export(PropertyHint.Range, "0, 0.05")]
	private float cameraSensitivity_H = 0.03f;
	[Export(PropertyHint.Range, "0, 0.05")]
	private float cameraSensitivity_V = 0.03f;

	private Vector3 SpringArmClamp = new Vector3(30, 30, 0);
	// private float maxCameraAngle = Mathf.DegToRad(89);
    // private float minCameraAngle = Mathf.DegToRad(-89);
	private Node3D cameraPivot;
	private Node3D body;
	private Vector3 rotation;
	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;

	public float DegToRad(float deg)
	{
		float rad = deg * ((float)Math.PI/180);
		return rad;
	}

	public override void _Ready()
	{
		// Access nodes we'll need from our scene here
		Input.MouseMode = Input.MouseModeEnum.Captured;
		cameraPivot = GetNode<Node3D>("CameraPivot");
		body = GetNode<Node3D>("Body");
		rotation = body.Rotation;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion eventMouseMotion)
		{
			cameraPivot.RotateY(DegToRad(-eventMouseMotion.Relative.X * cameraSensitivity_H));
			cameraPivot.RotateX(DegToRad(-eventMouseMotion.Relative.Y * cameraSensitivity_V));
			cameraPivot.Rotation = cameraPivot.Rotation.Clamp(-SpringArmClamp, SpringArmClamp);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("left", "right", "forward", "backward");
		Vector3 direction = (Transform.Basis * new Vector3(-inputDir.X, 0, -inputDir.Y)).Normalized();
		direction = direction.Rotated(Vector3.Up, cameraPivot.Rotation.Y);
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
			
			//rotation.Y = Mathf.LerpAngle(cameraPivot.Rotation.Y, MathF.Atan2(velocity.X, velocity.Z), 0.05f);
			rotation.Y = cameraPivot.Rotation.Y;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);

			//rotation.Y = cameraPivot.Rotation.Y;
		}
		
		body.Rotation = new Vector3(0, rotation.Y, 0);

		Velocity = velocity;
		MoveAndSlide();
	}
}
