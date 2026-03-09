using Godot;
using System;

public partial class Pistol2 : Node3D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{



	}
	public override void _Input(InputEvent @event)
{
		if (@event.IsActionPressed("WOW")){
			Node3D parentNode2D = GetParent<Node3D>();
			Vector3 PLP = parentNode2D.Position;
			Position = new Vector3(10,10,10);
			GD.Print($"Parent Local Position: {PLP}");
		}

}
}
