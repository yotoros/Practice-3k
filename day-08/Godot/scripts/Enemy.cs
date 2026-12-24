using Godot;

// Падающий слизень: двигается физикой и отскакивает от пола
public partial class Enemy : RigidBody2D
{
	public void Respawn()
	{
		Freeze = false;
		LinearVelocity = Vector2.Zero;
		AngularVelocity = 0f;
		var pos = new Vector2((float)GD.RandRange(60.0, 420.0), 80f);
		PhysicsServer2D.BodySetState(GetRid(), PhysicsServer2D.BodyState.Transform, new Transform2D(0f, pos));
		ApplyCentralImpulse(new Vector2((float)GD.RandRange(-160.0, 160.0), 0f));
	}
}
