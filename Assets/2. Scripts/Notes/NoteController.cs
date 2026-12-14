using UnityEngine;
using System;

namespace Deforestation.Notes
{
	public class NoteController : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		private bool _isActive = false;

		[SerializeField] private GameObject _panelNotes;
		[SerializeField]private NotePanel _notePanel;
		#endregion

		#region Unity 
		private void Start()
		{
			_panelNotes.SetActive(false);
		}

		private void Update()
		{
			if (FinalCinematicVideo.IsVideoPlaying)
				return;

			if (Input.GetKeyUp(KeyCode.N))
			{
				if (_isActive)
					CloseNotes();
				else
					OpenNotes();
			}

		}
		#endregion

		#region Public Methods
		public void CloseNotes()
		{
			_isActive = false;

			Time.timeScale = 1f;

			_panelNotes.SetActive(false);

			GameController.Instance.PlayerController.enabled = true;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			
		}

		public void OpenNotes()
		{
			GameController.Instance.UIGameController.CloseAllPanels();

			_isActive = true;
			_notePanel.RefreshNotes();
			_panelNotes.SetActive(true);

			Time.timeScale = 0f;

			GameController.Instance.PlayerController.enabled = false;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;

		}
		#endregion

		#region Private Methods
		#endregion
	}
}