using Deforestation;
using Deforestation.Recolectables;
using System;
using UnityEngine;

namespace Deforestation.Player
{

	public class PlayerHealSystem : MonoBehaviour
	{
		#region Properties
		public event Action OnShowHealMessage;
		public event Action OnHideHealMessage;
		public event Action<float> OnHealProgressChanged;
		public event Action<int, int, int, int> OnHealResourcesChanged;
		public event Action<bool> OnHealingStateChanged;
		#endregion

		#region Fiels
		[SerializeField] private float _healAmount = 20f;
		[SerializeField] private float _healHoldTime = 3f;
		[SerializeField] private int _crystalBlueCost = 3;
		[SerializeField] private float _messageDuration = 6f;
		[SerializeField] private int _crystalGreenCost = 2;
		private Inventory _inventory => GameController.Instance.Inventory;
		private float _holdTimer;
		private bool _panelShown;
		private bool _isHealing;

		private float _messageTimer;
		private bool _insufficientMessageShown;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{
			if (GameController.Instance.MachineModeOn)
			{
				_insufficientMessageShown = false;
				HidePanel();
				return;
			}

			bool canHealNow = GameController.Instance.PlayerHealth.CurrentHealth < GameController.Instance.PlayerHealth.MaxHealth;

			if (!canHealNow)
			{
				_insufficientMessageShown = false;
				HidePanel();
				return;
			}

			if (!_panelShown)
			{
				_panelShown = true;
				OnShowHealMessage?.Invoke();
			}

			int blue = GetAmount(RecolectableType.CrystalBlue);
			int green = GetAmount(RecolectableType.CrystalGreen);

			OnHealResourcesChanged?.Invoke(blue, _crystalBlueCost, green, _crystalGreenCost);

			bool hasResources = blue >= _crystalBlueCost && green >= _crystalGreenCost;

			if (!hasResources)
			{
				ResetHealing();

				if (!_insufficientMessageShown)
				{
					_insufficientMessageShown = true;
					_messageTimer = _messageDuration;

					ShowPanel();
				}

				OnHealResourcesChanged?.Invoke(blue, _crystalBlueCost, green, _crystalGreenCost);

				if (_panelShown)
				{
					_messageTimer -= Time.deltaTime;

					if (_messageTimer <= 0f)
						HidePanel();
				}

				return;
			}

			_insufficientMessageShown = false;

			ShowPanel();

			OnHealResourcesChanged?.Invoke(
				blue, _crystalBlueCost,
				green, _crystalGreenCost
			);

			if (Input.GetKey(KeyCode.H))
			{
				if (!_isHealing)
				{
					_isHealing = true;
					OnHealingStateChanged?.Invoke(true);
				}

				_holdTimer += Time.deltaTime;

				OnHealProgressChanged?.Invoke(_holdTimer / _healHoldTime);

				if (_holdTimer >= _healHoldTime)
				{
					_inventory.UseResource(RecolectableType.CrystalBlue, _crystalBlueCost);
					_inventory.UseResource(RecolectableType.CrystalGreen, _crystalGreenCost);

					GameController.Instance.PlayerHealth.Heal(_healAmount);

					ResetHealing();
				}
			}
			else
			{
				ResetHealing();
			}
		}

		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		private int GetAmount(RecolectableType type)
		{
			return _inventory.InventoryStack.TryGetValue(type, out int amount) ? amount : 0;
		}

		private void ResetHealing()
		{
			_holdTimer = 0f;

			if (_isHealing)
			{
				_isHealing = false;
				OnHealingStateChanged?.Invoke(false);
			}

			OnHealProgressChanged?.Invoke(0f);
		}
		private void HidePanel()
		{
			ResetHealing();

			if (_panelShown)
			{
				_panelShown = false;
				OnHideHealMessage?.Invoke();
			}
		}
		private void ShowPanel()
		{
			if (_panelShown)
				return;

			_panelShown = true;
			OnShowHealMessage?.Invoke();
		}
		#endregion

	}
}