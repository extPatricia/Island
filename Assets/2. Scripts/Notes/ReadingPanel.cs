using Deforestation.Dialogue;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace Deforestation.Notes
{
	public class ReadingPanel : MonoBehaviour
	{
		#region Properties
		public bool IsOpen => gameObject.activeSelf;
		#endregion

		#region Fields
		[SerializeField] private TextMeshProUGUI _noteTitle;
		[SerializeField] private TextMeshProUGUI _noteText;

		private DialogueData _dialogueData;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				Hide();
			}
		}
		#endregion

		#region Public Methods
		public void Show(string title, string text, DialogueData dialogue = null)
		{
			_noteTitle.text = title;
			_noteText.text = text;

			_dialogueData = dialogue;

			gameObject.SetActive(true);

			GameController.Instance.PlayerController.enabled = false;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}

		public void Hide()
		{

			if ( _dialogueData != null )
			{
				StartCoroutine(StartDialogueAfterClosing());				
			}
			else
			{
				gameObject.SetActive(false);
			}

			GameController.Instance.PlayerController.enabled = true;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}
		#endregion

		#region Private Methods
		private IEnumerator StartDialogueAfterClosing()
		{
			yield return new WaitForSeconds(1f);

			GameController.Instance.DialogueManager.StartDialogue(_dialogueData);
			
			gameObject.SetActive(false);
		}
		#endregion

	}
}