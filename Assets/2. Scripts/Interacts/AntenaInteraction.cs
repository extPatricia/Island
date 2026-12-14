using Deforestation.Dialogue;
using Deforestation.Dinosaurs;
using Deforestation.Recolectables;
using Deforestation.UI;
using System;
using System.Collections;
using UnityEngine;

namespace Deforestation.Interacts
{
	public class AntenaInteraction : MonoBehaviour, IInteractable
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private float _assemblyHoldTime = 3f;
		[SerializeField] private InteractableInfo _interactableInfo;
		[SerializeField] private float _choiceDelay = 2f;
		// TO Version 1.2
		//[SerializeField] private WaveManager _waveManager;

		[Header("Audio")]
		[SerializeField] private DialogueData _assemblyDialogue;

		[Header("Final")]
		[SerializeField] private DialogueData _assemblySecondDialogue;
		[SerializeField] private FinalChoicePanel finalChoicePanel;
		private Inventory _inventory => GameController.Instance.Inventory;

		private bool _isAssembled;
		private bool _isAssembling;
		private float _holdTimer;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{
			if (_isAssembled)
				return;

			if (!_isAssembling)
				return;


			if (Input.GetKey(KeyCode.E))
			{
				_holdTimer += Time.deltaTime;

				GameController.Instance.UIGameController.ShowFeedbackAntena("Mounting antenna");
				GameController.Instance.UIGameController.ShowAntenaProgress(_holdTimer / _assemblyHoldTime);

				if (_holdTimer >= _assemblyHoldTime)
				{
					AssembleAntenna();
				}
			}
			else
			{
				CancelAssembly();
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
			if (_isAssembled)
				return;

			if (!_inventory.HasResource(RecolectableType.Antenna, 2))
			{
				GameController.Instance.UIGameController.ShowFeedbackAntena("Missing antenna components");
				return;
			}

			_isAssembling = true;
			_holdTimer = 0;
		}
		#endregion

		#region Private Methods
		private void AssembleAntenna()
		{
			_isAssembled = true;
			_isAssembling = false;
			_holdTimer = 0;

			_inventory.UseResource(RecolectableType.Antenna, 2);

			GameController.Instance.UIGameController.HideAntenaProgress();

			GameController.Instance.DialogueManager.OnDialogueEnded += OnAssemblyDialogueEnded;
			GameController.Instance.DialogueManager.StartDialogue(_assemblyDialogue);

			//_waveManager.StartWave();
			//Destroy(this);

		}
		private void CancelAssembly()
		{
			_isAssembling = false;
			_holdTimer = 0;

			GameController.Instance.UIGameController.HideAntenaProgress();
		}

		private void OnAssemblyDialogueEnded()
		{
			GameController.Instance.DialogueManager.OnDialogueEnded -= OnAssemblyDialogueEnded;

			StartCoroutine(StartFinalDialogue());
		}

		private IEnumerator StartFinalDialogue()
		{
			yield return new WaitForSeconds(1f);

			GameController.Instance.DialogueManager.OnDialogueEnded += OnFinalDialogueEnded;

			GameController.Instance.DialogueManager.StartDialogue(_assemblySecondDialogue);
		}

		private void OnFinalDialogueEnded()
		{
			GameController.Instance.DialogueManager.OnDialogueEnded -= OnFinalDialogueEnded;

			StartCoroutine(ShowChoicesAfterDelay());
		}

		private IEnumerator ShowChoicesAfterDelay()
		{
			yield return new WaitForSecondsRealtime(_choiceDelay);

			finalChoicePanel.ShowChoices();
		}
		#endregion

	}
}