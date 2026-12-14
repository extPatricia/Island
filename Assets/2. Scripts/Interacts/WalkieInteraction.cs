using Cinemachine;
using Deforestation.Dialogue;
using Deforestation.Recolectables;
using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

namespace Deforestation.Interacts
{

	public class WalkieInteraction : MonoBehaviour, IInteractable
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private InteractableInfo _interactableInfo;
		[SerializeField] private DialogueData _walkieDialogue;

		[Header("Camera")]
		[SerializeField] private CinemachineVirtualCamera _walkieCamera;

		private bool _isInteracting = false;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{
			if (Input.GetKeyUp(KeyCode.Escape))
			{
				EndInteraction();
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
			if (_isInteracting) return;

			StartInteraction();
		}
		#endregion

		#region Private Methods
		private void StartInteraction()
		{
			_isInteracting = true;

			_walkieCamera.Priority = 20;
					
			GameController.Instance.CharacterController.enabled = false;
			GameController.Instance.PlayerController.enabled = false;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;

			GameController.Instance.DialogueManager.OnDialogueEnded += EndInteraction;
			GameController.Instance.DialogueManager.StartDialogue(_walkieDialogue);
		}

		private void EndInteraction()
		{
			_isInteracting = false;

			GameController.Instance.DialogueManager.OnDialogueEnded -= EndInteraction;

			_walkieCamera.Priority = 0;

			GameController.Instance.CharacterController.enabled = true;
			GameController.Instance.PlayerController.enabled = true;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;

			GameController.Instance.DialogueManager.StopCurrentDialogue();
		}
		#endregion

	}
}