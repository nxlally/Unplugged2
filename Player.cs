using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export] public float MoveSpeed = 180f;
	[Export] public float MaxHealth = 100f;
	[Export] public float MaxHunger = 100f;
	[Export] public float HungerDrainPerSecond = 2.5f;
	[Export] public float StarvationDamagePerSecond = 5f;

	public float Health { get; private set; }
	public float Hunger { get; private set; }
	public int Wood { get; private set; }
	public int Berries { get; private set; }

	[Signal] public delegate void StatsChangedEventHandler(float health, float hunger, int wood, int berries);
	[Signal] public delegate void PlayerDiedEventHandler();

	private bool _isDead;

	public override void _Ready()
	{
		Health = MaxHealth;
		Hunger = MaxHunger;
		EmitStats();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_isDead) return;

		float dt = (float)delta;

		Vector2 inputDir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		Velocity = inputDir * MoveSpeed;
		MoveAndSlide();

		UpdateSurvivalNeeds(dt);
	}

	private void UpdateSurvivalNeeds(float dt)
	{
		bool changed = false;

		if (Hunger > 0f)
		{
			Hunger = Mathf.Max(0f, Hunger - HungerDrainPerSecond * dt);
			changed = true;
		}
		else if (Health > 0f)
		{
			Health = Mathf.Max(0f, Health - StarvationDamagePerSecond * dt);
			changed = true;

			if (Health <= 0f)
			{
				_isDead = true;
				EmitSignal(SignalName.PlayerDied);
			}
		}

		if (changed)
		{
			EmitStats();
		}
	}

	public void CollectResource(string resourceType, int amount, float restoreHunger)
	{
		if (_isDead) return;

		if (resourceType == "Wood")
		{
			Wood += amount;
		}
		else if (resourceType == "Berry")
		{
			Berries += amount;
			if (restoreHunger > 0f)
			{
				Hunger = Mathf.Min(MaxHunger, Hunger + restoreHunger);
			}
		}

		EmitStats();
	}

	private void EmitStats()
	{
		EmitSignal(SignalName.StatsChanged, Health, Hunger, Wood, Berries);
	}
}
