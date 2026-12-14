using Cinemachine;
using Deforestation.Recolectables;
using DG.Tweening;
using System;
using UnityEngine;

namespace Deforestation.Interacts
{
	public enum OpenDoorInteractionType
	{
		Normal,
		LockedHouse1,
		LockedHouse2,
		Warehouse
	}
	public class OpenDoorInteraction : MonoBehaviour, IInteractable
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private Transform _door;
		[SerializeField] private InteractableInfo _interactableInfo;
		[SerializeField] private OpenDoorInteractionType _type;
		[SerializeField] private GameObject _wallDoorWarehouse;
		[SerializeField] private GameObject _triggerWarehouse;

		[Header("Door")]
		[SerializeField] private float _openY = -6f;
		[SerializeField] private float _openDuration = 2f;
		private Inventory _inventory => GameController.Instance.Inventory;

		private bool _isDoorOpen = false;
		private Vector3 _initialDoorPosition;
		private Tween _doorTween;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			_initialDoorPosition = _door.localPosition;
		}

		// Update is called once per frame
		void Update()
		{
			

		}
		#endregion

		#region Public Methods
		public InteractableInfo GetInfo()
		{
			if (_isDoorOpen)
			{
				_interactableInfo.Action = "Close the door";
			}
			else
			{
				_interactableInfo.Action = "Open the door";
			}


			return _interactableInfo;
		}

		public void Interact()
		{
			if (_isDoorOpen)
			{
				CloseDoor();
				return;
			}

			if (_type == OpenDoorInteractionType.LockedHouse1)
			{
				CheckInventory();
			}
			else if (_type == OpenDoorInteractionType.LockedHouse2)
			{
				CheckInventory();
			}
			else if (_type == OpenDoorInteractionType.Warehouse)
			{
				CheckInventory();
			}
			else
			{
				OpenDoor();
			}
		}

		public void CloseForTransition()
		{
			if (!_isDoorOpen)
				return;

			CloseDoor();
		}
		#endregion

		#region Private Methods
		private void CheckInventory()
		{

			if (_type == OpenDoorInteractionType.LockedHouse1 && !_inventory.HasResource(RecolectableType.Key1, 1))
			{
				GameController.Instance.UIGameController.ShowMessagePuzzle("You need a key to open this door");
				return;
			}
			else if (_type == OpenDoorInteractionType.LockedHouse2 && !_inventory.HasResource(RecolectableType.Key2, 1))
			{
				GameController.Instance.UIGameController.ShowMessagePuzzle("You need a key to open this door");
				return;
			}
			else if (_type == OpenDoorInteractionType.Warehouse && !_inventory.HasResource(RecolectableType.KeyCard, 1))
			{
				GameController.Instance.UIGameController.ShowMessagePuzzle("You need a key to open this door");
				return;
			}
			else  
			{
				OpenDoor();
			}
		}


		private void OpenDoor()
		{
			_isDoorOpen = true;

			if (_type == OpenDoorInteractionType.Warehouse)
			{
				GameController.Instance.AudioController.SetDoorWarehouseSound();

				_doorTween?.Kill();

				_doorTween =_door.DOLocalMoveY(_openY, _openDuration)
					.SetEase(Ease.InOutQuad);

				if (_wallDoorWarehouse != null)
				{
					//disable trigger of wall 
					_wallDoorWarehouse.GetComponent<Collider>().enabled = false;	
				}

				_triggerWarehouse.SetActive(true);
			}
			else
			{
				GameController.Instance.AudioController.PlayUnlockSound();
				_door.transform.DOLocalRotate(new Vector3(0, 10, 0), 1.5f).SetEase(Ease.OutBack);
			}

		}

		private void CloseDoor()
		{
			_isDoorOpen = false;

			if (_type == OpenDoorInteractionType.Warehouse)
			{
				_doorTween?.Kill();

				_doorTween = _door.DOLocalMove(_initialDoorPosition, _openDuration)
					.SetEase(Ease.InOutQuad);

				if (_wallDoorWarehouse != null)
					_wallDoorWarehouse.GetComponent<Collider>().enabled = true;

				_triggerWarehouse.SetActive(false);
			}
			else
			{
				// Modificar la posición local de la puerta
				_door.transform.DOLocalRotate(new Vector3(0, 90, 0), 1.5f).SetEase(Ease.OutBack);
			}
		}

		#endregion

	}
}