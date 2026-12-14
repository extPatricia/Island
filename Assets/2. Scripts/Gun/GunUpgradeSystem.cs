using Deforestation.Recolectables;
using System;
using UnityEngine;

namespace Deforestation.Gun
{
	public enum GunUpgradeType
	{
		CombatModule,
		DrillModule,
		EnergyModule 
	}
	public class GunUpgradeSystem : MonoBehaviour
	{
		#region Properties
		public bool HasCombatModule => _combatModule;
		public bool HasDrillModule => _drillModule;
		public bool HasEnergyModule => _energyModule;

		#endregion

		#region Fields
		[Header("Upgrade State")]
		[SerializeField] private bool _combatModule;
		[SerializeField] private bool _drillModule;
		[SerializeField] private bool _energyModule;

		[Header("Combat Module Cost")]
		[SerializeField] private int _combatRock = 5;
		[SerializeField] private int _combatMetal = 4;

		[Header("Drill Module Cost")]
		[SerializeField] private int _drillCrystalPurple = 5;
		[SerializeField] private int _drillMetal = 5;

		[Header("Energy Module Cost")]
		[SerializeField] private int _energyCrystalBlue = 7;
		[SerializeField] private int _energyWood = 5;

		private Inventory _inventory => GameController.Instance.Inventory;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			
		}

		// Update is called once per frame
		void Update()
		{

		}
		#endregion

		#region Public Methods
		public bool TryBuyUpgrade(GunUpgradeType upgrade)
		{
			if (IsUnlocked(upgrade))
				return false;

			if (!HasEnoughResources(upgrade))
				return false;

			ConsumeResources(upgrade);

			SetUnlocked(upgrade, true);

			Debug.Log($"Upgrade purchased: {upgrade}");

			return true;
		}
		public bool IsUnlocked(GunUpgradeType upgrade)
		{
			switch (upgrade)
			{
				case GunUpgradeType.CombatModule:
					return _combatModule;

				case GunUpgradeType.DrillModule:
					return _drillModule;

				case GunUpgradeType.EnergyModule:
					return _energyModule;

				default:
					return false;
			}
		}
		#endregion

		#region Private Methods
		private bool HasEnoughResources(GunUpgradeType upgrade)
		{
			switch (upgrade)
			{
				case GunUpgradeType.CombatModule:
					return
						_inventory.HasResource(RecolectableType.Rock, _combatRock)
						&& _inventory.HasResource(RecolectableType.Metal, _combatMetal);

				case GunUpgradeType.DrillModule:
					return
						_inventory.HasResource(RecolectableType.CrystalPurple, _drillCrystalPurple) &&
						_inventory.HasResource(RecolectableType.Metal, _drillMetal);

				case GunUpgradeType.EnergyModule:
					return
						_inventory.HasResource(RecolectableType.CrystalBlue, _energyCrystalBlue) &&
						_inventory.HasResource(RecolectableType.Wood, _energyWood);
			}

			return false;
		}

		private void ConsumeResources(GunUpgradeType upgrade)
		{
			switch (upgrade)
			{
				case GunUpgradeType.CombatModule:
					_inventory.UseResource(RecolectableType.Rock, _combatRock);
					_inventory.UseResource(RecolectableType.Metal, _combatMetal);
					break;

				case GunUpgradeType.DrillModule:
					_inventory.UseResource(RecolectableType.CrystalPurple, _drillCrystalPurple);
					_inventory.UseResource(RecolectableType.Metal, _drillMetal);
					break;

				case GunUpgradeType.EnergyModule:
					_inventory.UseResource(RecolectableType.CrystalBlue, _energyCrystalBlue);
					_inventory.UseResource(RecolectableType.Wood, _energyWood);
					break;
			}
		}

		private void SetUnlocked(GunUpgradeType upgrade, bool value)
		{
			switch (upgrade)
			{
				case GunUpgradeType.CombatModule:
					_combatModule = value;
					break;

				case GunUpgradeType.DrillModule:
					_drillModule = value;
					break;

				case GunUpgradeType.EnergyModule:
					_energyModule = value;
					break;
			}
		}

		#endregion

	}
}
