using Cinemachine;
using Deforestation.Dialogue;
using Deforestation.Recolectables;
using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

namespace Deforestation.Interacts
{

	public class RadioInteraction : MonoBehaviour, IInteractable
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private InteractableInfo _interactableInfo;
		[SerializeField] private DialogueData _radioDialogue;
		[SerializeField] private float _delayBeforeDialogue = 2f;

		[Header("Camera")]
		[SerializeField] private CinemachineVirtualCamera _radioCamera;

		private bool _isInteracting = false;
		private Coroutine _radioCoroutine;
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
			_interactableInfo.Type = "Record";
			return _interactableInfo;
		}

		public void Interact()
		{
			if (_isInteracting) return;

			StartInteraction();

			StartCoroutine(StartVoiceeRecord());

			_radioCoroutine = StartCoroutine(StartVoiceeRecord());
		}

		private IEnumerator StartVoiceeRecord()
		{
			GameController.Instance.AudioController.PlayInterference();

			yield return new WaitForSeconds(_delayBeforeDialogue);

			GameController.Instance.DialogueManager.StartDialogue(_radioDialogue);
		}
		#endregion

		#region Private Methods
		private void StartInteraction()
		{
			_isInteracting = true;

			GameController.Instance.DialogueManager.OnDialogueEnded += EndInteraction;

			_radioCamera.Priority = 20;
					
			GameController.Instance.CharacterController.enabled = false;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}

		private void EndInteraction()
		{
			if (!_isInteracting) return;

			_isInteracting = false;

			if (_radioCoroutine != null)
			{
				StopCoroutine(_radioCoroutine);
				_radioCoroutine = null;
			}

			GameController.Instance.DialogueManager.OnDialogueEnded -= EndInteraction;

			_radioCamera.Priority = 0;

			GameController.Instance.CharacterController.enabled = true;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;

			GameController.Instance.DialogueManager.StopCurrentDialogue();
		}
		#endregion

	}
}