using Deforestation.Recolectables;
using System;
using UnityEngine;

namespace Deforestation.Stage
{
	public class FlashlightTrigger : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private float _craftHoldTime = 5f;
		private Inventory _inventory => GameController.Instance.Inventory;
		private FlashlightController _flashlightController => GameController.Instance.FlashlightController;

		private float _holdTimer;
		private bool _hasCrafted;
		private bool _playerInTrigger;

		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{
			if (!_playerInTrigger || _hasCrafted)
				return;

			bool canCraftNow = _inventory.HasResource(RecolectableType.Rock, 2) && _inventory.HasResource(RecolectableType.CrystalBlue, 2);

			if (!canCraftNow)
			{
				_holdTimer = 0f;
				return;
			}

			if (Input.GetKey(KeyCode.E))
			{
				_holdTimer += Time.deltaTime;

				GameController.Instance.UIGameController.ShowFeedbackAntena("Craft a flashlight");
				GameController.Instance.UIGameController.ShowAntenaProgress(_holdTimer / _craftHoldTime);

				if (_holdTimer >= _craftHoldTime)
				{
					CraftFlashlight();
				}
			}
			else
			{
				_holdTimer = 0f;
			}
		}
		#endregion

		#region Public Methods

		#endregion

		#region Private Methods
		private void OnTriggerEnter(Collider other)
		{
			if (!other.CompareTag("Player"))
				return;

			_playerInTrigger = true;

			if (!(_inventory.HasResource(RecolectableType.Rock, 2) && _inventory.HasResource(RecolectableType.CrystalBlue, 2)))
			{
				GameController.Instance.UIGameController.ShowMessagePuzzle("You need rock and crystal blue to craft a flashlight");
			}
			else
			{
				GameController.Instance.UIGameController.ShowMessagePuzzle("Hold [E] to craft a flashlight");
			}


		}
		private void OnTriggerExit(Collider other)
		{
			if (!other.CompareTag("Player"))
				return;

			_playerInTrigger = false;
			_holdTimer = 0f;
		}

		private void CraftFlashlight()
		{
			_holdTimer = 0f;
			_hasCrafted = true;

			_inventory.UseResource(RecolectableType.Rock, 2);
			_inventory.UseResource(RecolectableType.CrystalBlue, 2);

			if (_flashlightController != null)
			{
				_flashlightController.CraftFlashlight();
			}

			gameObject.SetActive(false);
		}
		#endregion

	}
}