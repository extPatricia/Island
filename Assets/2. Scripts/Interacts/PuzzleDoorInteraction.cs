using Cinemachine;
using Deforestation.Recolectables;
using DG.Tweening;
using System;
using UnityEngine;

namespace Deforestation.Interacts
{
	public class PuzzleDoorInteraction : MonoBehaviour, IInteractable
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private Transform _door;
		[SerializeField] private InteractableInfo _interactableInfo;
		[SerializeField] private Transform[] _gears;
		[SerializeField] private GameObject _triggerExitWarehouse;
		[SerializeField] private GameObject _gameDoor;

		[Header("Code")]
		[SerializeField] private int[] _correctPositions = {7, 2, 5};

		[Header("Camera")]
		[SerializeField] private CinemachineVirtualCamera _doorCamera;

		[Header("Door")]
		[SerializeField] private float _openY = -6f;
		[SerializeField] private float _openDuration = 2f;

		private Inventory _inventory => GameController.Instance.Inventory;
		private int[] _currentPositions = {1, 1, 1};
		private int _selectedGearIndex = 0;
		private bool _isInteracting = false;
		private Renderer[] _gearsRenderers;
		private Vector3[] _initialGearRotations;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			_gearsRenderers = new Renderer[_gears.Length];

			for (int i = 0; i < _gears.Length; i++)
			{
				_gearsRenderers[i] = _gears[i].GetComponent<Renderer>();
			}

			_initialGearRotations = new Vector3[_gears.Length];

			for (int i = 0; i < _gears.Length; i++)
			{
				_initialGearRotations[i] = _gears[i].localEulerAngles;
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
				EndPuzzleInteraction();
			}

			if (Input.GetKeyDown(KeyCode.E))
			{
				CheckPositions(_currentPositions);
			}

			if (Input.GetKeyDown(KeyCode.R))
			{
				RotateGear(_selectedGearIndex);
			}

			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				SelectPreviousGear();
			}

			if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				SelectNextGear();
			}
		}
		#endregion

		#region Public Methods
		public InteractableInfo GetInfo()
		{
			return _interactableInfo;
		}

		public void Interact()
		{
			if (_isInteracting) 
				return;

			if (!_inventory.HasResource(RecolectableType.Gears, 3)) 
			{
				GameController.Instance.UIGameController.ShowMessagePuzzle("You need 3 special gears to open this door.");
				return;
			}

			if (!_inventory.HasResource(RecolectableType.Serum, 6)) 
			{
				GameController.Instance.UIGameController.ShowMessagePuzzle("Collect all serum samples to proceed.");
				return;
			}

			StartPuzzleInteraction();
		}

		public void CheckPositions(int[] inputCode)
		{
			Debug.Log($"Checking positions: {string.Join(", ", inputCode)}");
			if (inputCode.Length != _correctPositions.Length)
				return;

			int incorrectCount = 0;

			for (int i = 0; i < _correctPositions.Length; i++)
			{
				if (inputCode[i] != _correctPositions[i])
				{
					incorrectCount++;
				}
			}

			if (incorrectCount == 0)
			{
				Debug.Log("Correct code entered.");
				UnlockPuzzle();
			}

		}
		#endregion

		#region Private Methods
		private void StartPuzzleInteraction()
		{
			GameController.Instance.FlashlightController.DisableFlashlight();

			_gameDoor.SetActive(true);

			_isInteracting = true;

			_doorCamera.Priority = 20;

			GameController.Instance.UIGameController.ShowPuzzleControls();

			GameController.Instance.CharacterController.enabled = false;
			GameController.Instance.PlayerController.enabled = false;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
		private void RotateGear(int index)
		{
			_currentPositions[index]++;   

			if (_currentPositions[index] > 8)
				_currentPositions[index] = 1;

			GameController.Instance.AudioController.PlayGearRotationSound();

			// Check if the current position matches the correct position and play a sound if it does
			if (_currentPositions[index] == _correctPositions[index])
			{
				GameController.Instance.AudioController.PlayCorrectSound();
			}

			Transform gear = _gears[index];

			float targetY = _initialGearRotations[index].y + ((_currentPositions[index] - 1) * 45f);

			Vector3 targetRotation = new Vector3(_initialGearRotations[index].x, targetY, _initialGearRotations[index].z);

			gear.DOKill();

			gear.DOLocalRotate(targetRotation, 0.5f);
		}
		private void EndPuzzleInteraction()
		{
			_gameDoor.SetActive(false);

			_isInteracting = false;

			_doorCamera.Priority = 0;

			GameController.Instance.UIGameController.HidePuzzleControls();

			GameController.Instance.CharacterController.enabled = true;
			GameController.Instance.PlayerController.enabled = true;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}
		private void UnlockPuzzle()
		{
			GameController.Instance.AudioController.PlayUnlockSound();

			EndPuzzleInteraction();

			_inventory.UseResource(RecolectableType.Gears, 3);

			_door.DOLocalMoveY(_openY, _openDuration)
				.SetEase(Ease.InOutQuad);

			_triggerExitWarehouse.SetActive(true);

			Destroy(gameObject);
		}

		private void SelectNextGear()
		{
			_selectedGearIndex++;

			if (_selectedGearIndex >= _gears.Length)
				_selectedGearIndex = 0;

			UpdateSelectionIndicator();
		}

		private void SelectPreviousGear()
		{
			_selectedGearIndex--;

			if (_selectedGearIndex < 0)
				_selectedGearIndex = _gears.Length - 1;

			UpdateSelectionIndicator();
		}

		private void UpdateSelectionIndicator()
		{
			for (int i = 0; i < _gears.Length; i++)
			{
				if (i == _selectedGearIndex)
				{
					_gearsRenderers[i].material.color = Color.yellow;
				}
				else
				{
					_gearsRenderers[i].material.color = Color.white;
				}
			}
		}
		#endregion

	}
}
