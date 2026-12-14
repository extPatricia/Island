using UnityEngine;
using System;
using Deforestation.UI;
using Deforestation.Recolectables;
using Deforestation.Dialogue;

namespace Deforestation.Interacts
{

	public class InteractionSystem : MonoBehaviour
	{
		#region Properties
		public event Action<string> OnShowInteraction;
		public event Action OnHideInteraction;
		#endregion

		#region Fields
		[SerializeField] UIGameController _uiGameController;
		[SerializeField] Inventory _inventory;
		private bool _isInteracting = false;
		private IInteractable _currentInteraction = null;

		[SerializeField] private float _radius = 2f;
		[SerializeField] private float _maxDistance = 3f;

		[SerializeField] private DialogueData _firstNoteTutorial;
		[SerializeField] private DialogueData _firstResourceTutorial;
		[SerializeField] private DialogueData _upgradeGunTutorial;

		private bool _firstNoteCollected = false;
		private bool _firstResourceCollected;
		#endregion

		#region Unity Callbacks
		private void Update()
		{
			if (GameController.Instance.DialogueManager.IsDialogueActive)
				return;

			if (_isInteracting && Input.GetKeyDown(KeyCode.E))
			{
				// Si la interaccion es recolectable, la guardamos para luego agregarla al inventario
				if (_currentInteraction is Recolectable recolectable)
				{
					bool isFirstNote = !_inventory.HasResource(RecolectableType.Note);
					bool isFirstResource = !_inventory.HasAnyResource();
					bool isFirstMetal = !_inventory.HasResource(RecolectableType.Metal);

					_inventory.AddRecolectable(recolectable.Type, recolectable.Count);

					if (recolectable.Type == RecolectableType.Note)
					{
						GameController.Instance.NoteManager.AddNote(recolectable.ReadingData);

						if (recolectable.DialogueData != null)
						{
							_uiGameController.ShowNote(recolectable.ReadingData.noteTitle, recolectable.ReadingData.noteText, recolectable.DialogueData);
						}
						else
						{
							_uiGameController.ShowNote(recolectable.ReadingData.noteTitle, recolectable.ReadingData.noteText);
						}

						if (isFirstNote)
						{
							_firstNoteCollected = true;
							_uiGameController.ShowNote(recolectable.ReadingData.noteTitle, recolectable.ReadingData.noteText, _firstNoteTutorial);
						}

					}

					if (isFirstResource && recolectable.Type != RecolectableType.Note)
					{
						_firstResourceCollected = true;
						GameController.Instance.DialogueManager.StartDialogue(_firstResourceTutorial);
					}

					if (isFirstMetal && recolectable.Type == RecolectableType.Metal)
					{
						GameController.Instance.DialogueManager.StartDialogue(_upgradeGunTutorial);
					}
				}
				
				_currentInteraction.Interact();
			}
		}
		private void FixedUpdate()
		{
			if (GameController.Instance.DialogueManager.IsDialogueActive)
			{
				_isInteracting = false;
				_currentInteraction = null;
				OnHideInteraction?.Invoke();
				return;
			}

			RaycastHit hit;

			//if(Physics.SphereCast(Camera.main.transform.position, _radius, Camera.main.transform.forward, out hit, _maxDistance))
			//{
			//	IInteractable interacion = hit.collider.GetComponent<IInteractable>();
			//	if (interacion != null)
			//	{
			//		if (_uiGameController.IsNotePanelOpen)
			//		{
			//			_isInteracting = false;
			//			_currentInteraction = null;
			//			OnHideInteraction.Invoke();
			//			return;
			//		}

			//		GameController.Instance.SetCurrentTree(null);

			//		InteractableInfo info = interacion.GetInfo();
			//		OnShowInteraction.Invoke("[E] " + info.Action + " " + info.Type);
			//		_isInteracting = true;
			//		_currentInteraction = interacion;
			//		return;
			//	}
			//}

			if (Physics.Raycast(Camera.main.transform.position,	Camera.main.transform.forward, out hit,	_maxDistance))
			{
				IInteractable interaction =	hit.collider.GetComponentInParent<IInteractable>();

				if (interaction != null)
				{
					if (_uiGameController.IsNotePanelOpen)
					{
						_isInteracting = false;
						_currentInteraction = null;
						OnHideInteraction?.Invoke();
						return;
					}

					GameController.Instance.SetCurrentTree(null);

					InteractableInfo info = interaction.GetInfo();

					OnShowInteraction?.Invoke("[E] " + info.Action + " " + info.Type);

					_isInteracting = true;
					_currentInteraction = interaction;
					return;
				}
			}

			_isInteracting = false;
			GameController.Instance.SetCurrentTree(null);
			OnHideInteraction.Invoke();
		}

		private void OnDrawGizmos()
		{
			if(Camera.main != null)
			{
				Vector3 startPosition = Camera.main.transform.position;
				Vector3 direction = Camera.main.transform.forward;

				Gizmos.color = Color.red;
				Gizmos.DrawWireSphere(startPosition, _radius);
				Gizmos.DrawWireSphere(startPosition + direction * _maxDistance, _radius);
				Gizmos.DrawLine(startPosition, startPosition + direction * _maxDistance);


			}
		}
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		#endregion

	}

}