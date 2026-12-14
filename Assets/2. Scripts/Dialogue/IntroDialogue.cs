using Deforestation;
using Deforestation.Dialogue;
using Deforestation.UI;
using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class IntroDialogue : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[Header("Introduction")]
	[SerializeField] private GameObject _introPanel;
	[SerializeField] private CanvasGroup _introCanvasGroup;
	[SerializeField] private float _fadeDuration = 1.5f;

	[Header("Tutorial Dialogue")]
	[SerializeField] private DialogueData _dialogueTutorial;

	[Header("Radio Dialogue")]
	[SerializeField] private DialogueData _introDialogue;
	[SerializeField] private float _delayBeforeStart = 6f;
	[SerializeField] private float _delayBeforeDialogue = 12f;
	#endregion

	private void Start()
	{
		StartCoroutine(Introduction());
	}
	private IEnumerator Introduction()
	{
		GameController.Instance.CharacterController.enabled = false;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;

		_introPanel.SetActive(true);
		_introCanvasGroup.alpha = 1.0f;

		yield return new WaitUntil(() => Input.anyKeyDown);

		yield return _introCanvasGroup
			.DOFade(0f, _fadeDuration)
			.SetUpdate(true)
			.WaitForCompletion();

		_introPanel.SetActive(false);

		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;

		GameController.Instance.DialogueManager.OnDialogueEnded += OnFirstDialogueEnded;
		GameController.Instance.DialogueManager.StartDialogue(_dialogueTutorial);
	}

	private void OnFirstDialogueEnded()
	{
		GameController.Instance.DialogueManager.OnDialogueEnded -= OnFirstDialogueEnded;

		GameController.Instance.CharacterController.enabled = true;

		StartCoroutine(StartRadioSequence());
	}

	private IEnumerator StartRadioSequence()
	{
		yield return new WaitForSeconds(_delayBeforeStart);

		GameController.Instance.AudioController.PlayRadio();

		yield return new WaitForSeconds(_delayBeforeDialogue);

		GameController.Instance.DialogueManager.StartDialogue(_introDialogue);
	}
}
