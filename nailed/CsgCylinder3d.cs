using Godot;
using System;

public partial class CsgCylinder3d : CsgCylinder3D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Node3D parentNode2D = GetParent<Node3D>();
		Vector3 parentLocalPosition = parentNode2D.Position;
		GD.Print($"Parent Local Position: {parentLocalPosition}");
	}
}
