using UnityEngine;
using System;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Deforestation.Notes
{
	public class NoteButton : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private TextMeshProUGUI _title;
		[SerializeField] private GameObject _lock;
		[SerializeField] private Button _button;

		private ReadingPanel _readingPanel;
		private ReadingData _readingData;
		private bool _isUnlocked => _readingData != null && !_lock.activeSelf;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			
		}

		// Update is called once per frame
		void Update()
		{
			if (Input.GetKeyDown(KeyCode.L))
			{
				OpenNote();
			}
		}
		#endregion

		#region Public Methods
		public void SetReadingData(ReadingData readingData, bool unlocked)
		{
			_readingData = readingData;

			_button.interactable = unlocked;

			if (unlocked)
			{
				_title.text = readingData.noteTitle;
				_lock.SetActive(false);
			}
			else
			{
				_title.text = "???";
				_lock.SetActive(true);
			}

		}

		public void SetReadingPanel(ReadingPanel readingPanel)
		{
			_readingPanel = readingPanel;
		}

		public void OpenNote()
		{
			if (_readingData == null)
				return;

			if (!_isUnlocked)
				return;

			_readingPanel.Show(_readingData.noteTitle, _readingData.noteText);
		}
		#endregion

		#region Private Methods

		#endregion

	}
}