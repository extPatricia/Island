using Cinemachine;
using Deforestation;
using Deforestation.Dialogue;
using System;
using UnityEngine;
using static Deforestation.Dialogue.DialogueData;

namespace Deforestation.Dialogue
{
	public class WarehouseDialogue : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[Header("Dialogue")]
		[SerializeField] private DialogueData _warehouseDialogue;

		[Header("Camera")]
		[SerializeField] private CinemachineVirtualCamera _warehouseCamera;
		[SerializeField] private int _cameraStartLine = 3;

		private bool _dialogueStarted;
		private int _currentLine;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			StartWarehouseDialogue();
		}

		// Update is called once per frame
		void Update()
		{

		}
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		private void StartWarehouseDialogue()
		{
			if (_dialogueStarted)
				return;

			_dialogueStarted = true;
			_currentLine = 0;

			GameController.Instance.CharacterController.enabled = false;
			GameController.Instance.PlayerController.enabled = false;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;

			GameController.Instance.DialogueManager.OnDialogueLineChanged += OnDialogueLineChanged;
			GameController.Instance.DialogueManager.OnDialogueEnded += OnDialogueEnded;

			GameController.Instance.DialogueManager.StartDialogue(_warehouseDialogue);
		}

		private void OnDialogueLineChanged(DialogueLine line)
		{
			_currentLine++;

			if (_currentLine >= _cameraStartLine)
			{
				_warehouseCamera.Priority = 20;

				GameController.Instance.DialogueManager.OnDialogueLineChanged -= OnDialogueLineChanged;
			}
		}

		private void OnDialogueEnded()
		{
			GameController.Instance.DialogueManager.OnDialogueEnded -= OnDialogueEnded;

			_warehouseCamera.Priority = 0;

			GameController.Instance.CharacterController.enabled = true;
			GameController.Instance.PlayerController.enabled = true;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;

			_dialogueStarted = false;
		}
		#endregion

	}
}