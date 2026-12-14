using Cinemachine;
using Deforestation.Dialogue;
using System;
using UnityEngine;

namespace Deforestation.Gun
{
	public class FoundWeaponTrigger : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private DialogueData _foundWeapon;

		[Header("Camera")]
		[SerializeField] private CinemachineVirtualCamera _weaponCamera;

		private bool _hasTriggered = false;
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
		#endregion

		#region Private Methods
		private void OnTriggerEnter(Collider other)
		{
			if (_hasTriggered || !other.CompareTag("Player"))
				return;

			_hasTriggered = true;

			_weaponCamera.Priority = 20;

			GameController.Instance.CharacterController.enabled = false;
			GameController.Instance.PlayerController.enabled = false;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;

			GameController.Instance.DialogueManager.OnDialogueEnded += OnDialogueEnded;
			GameController.Instance.DialogueManager.StartDialogue(_foundWeapon);		
		}

		private void OnDialogueEnded()
		{
			GameController.Instance.DialogueManager.OnDialogueEnded -= OnDialogueEnded;

			GameController.Instance.CharacterController.enabled = true;
			GameController.Instance.PlayerController.enabled = true;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;

			_weaponCamera.Priority = 0;

			Destroy(gameObject);
		}
		#endregion

	}
}