using Cinemachine;
using Deforestation.Recolectables;
using DG.Tweening;
using System;
using UnityEngine;

namespace Deforestation.Interacts
{
	public class LockInteraction : MonoBehaviour, IInteractable
	{

		#region Properties
		public bool IsUnlocked => !_isLocked;
		#endregion

		#region Fields
		[Header("Lock")]
		[SerializeField] private InteractableInfo _interactableInfo;
		[SerializeField] private Transform[] _codeWheels;

		[Header("Code")]
		[SerializeField] private int[] _correctCode = { 3, 7, 1 };

		[Header("Camera")]
		[SerializeField] private CinemachineVirtualCamera _lockCamera;


		private float _unlockDuration = 2f;
		private bool _isInteracting = false;
		private bool _isLocked = true;
		private int[] _currentCode = {1, 1, 1};
		private int _selectedWheelIndex = 0;
		private Renderer[] _wheelRenderers;
		private Vector3[] _initialWheelRotations;

		private Inventory _inventory => GameController.Instance.Inventory;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			_wheelRenderers = new Renderer[_codeWheels.Length];

			for (int i = 0; i < _codeWheels.Length; i++)
			{
				_wheelRenderers[i] = _codeWheels[i].GetComponent<Renderer>();
			}

			_initialWheelRotations = new Vector3[_codeWheels.Length];

			for (int i = 0; i < _codeWheels.Length; i++)
			{
				_initialWheelRotations[i] = _codeWheels[i].localEulerAngles;
			}

			UpdateSelectionIndicator();
		}

		// Update is called once per frame
		void Update()
		{
			if (!_isInteracting)
				return;

			if (Input.GetKeyDown(KeyCode.Escape))
			{
				EndLockInteraction();
			}

			if (Input.GetKeyDown(KeyCode.E))
			{
				CheckCode(_currentCode);
			}

			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				SelectPreviousWheel();
			}

			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				SelectNextWheel();
			}

			if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				IncreaseNumber(_selectedWheelIndex);
			}

			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				DecreaseNumber(_selectedWheelIndex);
			}
		}

		#endregion

		#region Public Methods
		public InteractableInfo GetInfo()
		{
			_interactableInfo.Type = "Lock";
			return _interactableInfo;
		}

		public void Interact()
		{
			if (!_isLocked || _isInteracting)
				return;

			if (!_inventory.HasResource(RecolectableType.Serum, 6))
			{
				GameController.Instance.UIGameController.ShowMessagePuzzle("Unlocking sequence aborted. Missing six serum samples.");
				return;
			}

			StartLockInteraction();
		}

		public void IncreaseNumber(int index)
		{
			if (!_isLocked)
				return;

			_currentCode[index]++;

			if (_currentCode[index] > 8)
				_currentCode[index] = 1;

			RotateWheel(index);
		}

		public void DecreaseNumber(int index)
		{
			if (!_isLocked)
				return;

			_currentCode[index]--;

			if (_currentCode[index] < 1)
				_currentCode[index] = 8;

			RotateWheel(index);
		}

		public void CheckCode(int[] inputCode)
		{
			if (inputCode.Length != _correctCode.Length)
				return;

			for (int i = 0; i < _correctCode.Length; i++)
			{
				if (inputCode[i] != _correctCode[i])
					return;
			}

			Unlock();
		}
		#endregion

		#region Private Methods
		private void StartLockInteraction()
		{
			_isInteracting = true;

			_lockCamera.Priority = 20;

			GameController.Instance.UIGameController.ShowLockControls();

			GameController.Instance.CharacterController.enabled = false;
			GameController.Instance.PlayerController.enabled = false;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}

		private void EndLockInteraction()
		{
			_isInteracting = false;
			
			_lockCamera.Priority = 0;

			GameController.Instance.UIGameController.HideLockControls();

			GameController.Instance.CharacterController.enabled = true;
			GameController.Instance.PlayerController.enabled = true;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}

		private void RotateWheel(int index)
		{
			Transform wheel = _codeWheels[index];

			float targetY = _initialWheelRotations[index].y + ((_currentCode[index] - 1) * 45f);

			Vector3 targetRotation = new Vector3(_initialWheelRotations[index].x, targetY, _initialWheelRotations[index].z
			);

			wheel.DOKill();

			wheel.DOLocalRotate(targetRotation, 0.5f);
		}

		private void Unlock()
		{
			_isLocked = false;

			GameController.Instance.AudioController.PlayUnlockSound();

			foreach (Transform wheel in _codeWheels)
			{
				wheel.DOKill();
			}

			EndLockInteraction();
		
			Destroy(gameObject, _unlockDuration);
		}
		private void SelectNextWheel()
		{
			_selectedWheelIndex++;

			if (_selectedWheelIndex >= _codeWheels.Length)
				_selectedWheelIndex = 0;

			UpdateSelectionIndicator();
		}

		private void SelectPreviousWheel()
		{
			_selectedWheelIndex--;

			if (_selectedWheelIndex < 0)
				_selectedWheelIndex = _codeWheels.Length - 1;

			UpdateSelectionIndicator();
		}

		private void UpdateSelectionIndicator()
		{
			for (int i = 0; i < _codeWheels.Length; i++)
			{
				if (i == _selectedWheelIndex)
				{
					_wheelRenderers[i].material.color = Color.yellow;
				}
				else
				{
					_wheelRenderers[i].material.color = Color.white;
				}
			}
		}
		#endregion

	}
}
