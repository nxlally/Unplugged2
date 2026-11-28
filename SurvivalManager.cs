using Godot;

public partial class SurvivalManager : Node2D
{
	[Export] public NodePath PlayerPath = new NodePath("Player");

	private Player _player;
	private float _survivalTime;
	private bool _gameOver;
	private float _logTimer;

	public override void _Ready()
	{
		_player = GetNode<Player>(PlayerPath);
		_player.StatsChanged += OnStatsChanged;
		_player.PlayerDied += OnPlayerDied;
	}

	public override void _Process(double delta)
	{
		if (_gameOver) return;

		float dt = (float)delta;
		_survivalTime += dt;
		_logTimer += dt;

		// Print lightweight status every 2 seconds while prototyping
		if (_logTimer >= 2f)
		{
			_logTimer = 0f;
			GD.Print($"Time: {_survivalTime:0.0}s | HP: {_player.Health:0} | Hunger: {_player.Hunger:0} | Wood: {_player.Wood} | Berries: {_player.Berries}");
		}
	}

	private void OnStatsChanged(float health, float hunger, int wood, int berries)
	{
		// Hook UI Label / ProgressBar updates here once you add HUD nodes
	}

	private void OnPlayerDied()
	{
		_gameOver = true;
		GD.Print($"You died in the forest! Survived {_survivalTime:0.1} seconds.");
	}
}
