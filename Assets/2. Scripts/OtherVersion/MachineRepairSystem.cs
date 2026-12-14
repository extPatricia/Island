//using Deforestation.Recolectables;
//using Deforestation.UI;
//using System;
//using UnityEngine;

//namespace Deforestation.Machine
//{
//	public class MachineRepairSystem : MonoBehaviour
//	{
//		#region Properties
//		#endregion

//		#region Fields
//		[Header("Repair Settings")]
//		[SerializeField] private float _repairAmount = 30f;
//		[SerializeField] private float _repairHoldTime = 3f;
//		[SerializeField] private KeyCode _repairKey = KeyCode.R;

//		[Header("Repair Cost")]
//		[SerializeField] private int _metalCost = 2;
//		[SerializeField] private int _crystalGreenCost = 4;

//		private MachineController _machine;
//		private Inventory _inventory;

//		private float _holdTimer;
//		private bool _isRepairing;
//		#endregion

//		#region Unity Callbacks
//		private void Awake()
//		{
//			_machine = GetComponent<MachineController>();
//		}
//		// Start is called before the first frame update
//		void Start()
//		{
//			_inventory = GameController.Instance.Inventory;
//		}

//		// Update is called once per frame
//		void Update()
//		{
//			if (!GameController.Instance.MachineModeOn)
//			{
//				CancelRepair();
//				return;
//			}

//			HealthSystem health = _machine.HealthSystem;

//			bool canRepair =
//				health.CurrentHealth < health.MaxHealth && _inventory.HasResource(RecolectableType.Metal, _metalCost) && _inventory.HasResource(RecolectableType.CrystalGreen, _crystalGreenCost);

//			if (!canRepair)
//			{
//				CancelRepair();
//				return;
//			}

//			if (Input.GetKeyDown(_repairKey))
//			{
//				_isRepairing = true;
//				_holdTimer = 0f;
//				GameController.Instance.UIGameController.ShowMachineRepairPanel();
//			}

//			if (!_isRepairing)
//				return;

//			if (Input.GetKey(_repairKey))
//			{
//				_holdTimer += Time.deltaTime;

//				GameController.Instance.UIGameController.SetMachineRepairProgress(_holdTimer / _repairHoldTime);

//				if (_holdTimer >= _repairHoldTime)
//				{
//					CompleteRepair();
//				}
//			}
//			else
//			{
//				CancelRepair();
//			}

//		}

//		#endregion

//		#region Public Methods
//		public bool TryRepairMachine()
//		{
//			HealthSystem health = _machine.HealthSystem;

//			if (health.CurrentHealth >= health.MaxHealth)
//				return false;

//			if (!_inventory.HasResource(RecolectableType.Metal, _metalCost) || !_inventory.HasResource(RecolectableType.CrystalGreen, _crystalGreenCost))
//			{
//				return false;
//			}

//			_inventory.UseResource(RecolectableType.Metal, _metalCost);

//			_inventory.UseResource(RecolectableType.CrystalGreen, _crystalGreenCost);

//			health.Heal(_repairAmount);
//			return true;
//		}
//		#endregion

//		#region Private Methods
//		private void CompleteRepair()
//		{
//			bool repaired = TryRepairMachine();

//			_holdTimer = 0f;
//			_isRepairing = false;

//			GameController.Instance.UIGameController.SetMachineRepairProgress(0f);
//			GameController.Instance.UIGameController.HideMachineRepairPanel();
//		}

//		private void CancelRepair()
//		{
//			if (!_isRepairing)
//				return;

//			_holdTimer = 0f;
//			_isRepairing = false;

//			GameController.Instance.UIGameController.SetMachineRepairProgress(0f);
//			GameController.Instance.UIGameController.HideMachineRepairPanel();
//		}
//		#endregion

//	}
//}