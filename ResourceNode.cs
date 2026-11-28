using Godot;

public partial class ResourceNode : Area2D
{
	[Export] public string ResourceType = "Berry"; // "Berry" or "Wood"
	[Export] public int Amount = 1;
	[Export] public float RestoreHunger = 15f;
	[Export] public float RespawnSeconds = 12f;

	private bool _available = true;
	private float _respawnTimer;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	public override void _Process(double delta)
	{
		if (_available) return;

		_respawnTimer -= (float)delta;
		if (_respawnTimer <= 0f)
		{
			SetAvailable(true);
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		if (!_available) return;

		if (body is Player player)
		{
			player.CollectResource(ResourceType, Amount, RestoreHunger);
			SetAvailable(false);
			_respawnTimer = RespawnSeconds;
		}
	}

	private void SetAvailable(bool available)
	{
		_available = available;
		Visible = available;
		Monitoring = available;
		// Temporarily commented out
		//SetDeferred(CollisionObject2D.PropertyName.Monitorable, available);
	}
}
