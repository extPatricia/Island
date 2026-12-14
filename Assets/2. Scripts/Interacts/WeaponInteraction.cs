using Deforestation.Dialogue;
using Deforestation.Gun;
using Deforestation.Recolectables;
using System;
using UnityEngine;

namespace Deforestation.Interacts
{

	public class WeaponInteraction : MonoBehaviour, IInteractable
	{
		#region Properties
		#endregion

		#region Fields
		[Header("Interaction")]
		[SerializeField] private InteractableInfo _interactableInfo;

		[Header("Weapon")]
		[SerializeField] private WeaponController _weaponController;

		[Header("Dialogues")]
		[SerializeField] private DialogueData _weaponPickupDialogue;

		private bool _hasBeenCollected;
		#endregion

		#region Unity Callbacks
		#endregion

		#region Public Methods
		public InteractableInfo GetInfo()
		{
			return _interactableInfo;
		}

		public void Interact()
		{
			if (_hasBeenCollected || _weaponController == null)
				return;

			_hasBeenCollected = true;

			_weaponController.Equip();

			HidePickup();
			
			if (_weaponPickupDialogue != null)
			{
				GameController.Instance.DialogueManager.OnDialogueEnded += OnPickupDialogueEnded;
				GameController.Instance.DialogueManager.StartDialogue(_weaponPickupDialogue);
			}
			else
			{
				Destroy(gameObject);
			}

		}
		#endregion

		#region Private Methods
		private void OnPickupDialogueEnded()
		{
			GameController.Instance.DialogueManager.OnDialogueEnded -= OnPickupDialogueEnded;
			Destroy(gameObject);
		}

		private void HidePickup()
		{
			foreach (Renderer renderer in GetComponentsInChildren<Renderer>())
				renderer.enabled = false;

			foreach (Collider col in GetComponentsInChildren<Collider>())
				col.enabled = false;
		}
		#endregion

	}
}