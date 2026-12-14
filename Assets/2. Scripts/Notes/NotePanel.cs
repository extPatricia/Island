using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Deforestation.Notes
{
	public class NotePanel : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private NoteManager _noteManager;
		[SerializeField] private NoteButton _noteButton;
		[SerializeField] private Transform _content;
		[SerializeField] private ReadingPanel _readingPanel;

		private List<NoteButton> _noteButtonsList = new List<NoteButton>();
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			CreateIndividualNotes();
		}

		// Update is called once per frame
		void Update()
		{

		}
		#endregion

		#region Public Methods
		public void RefreshNotes()
		{

			for (int i = 0; i < _noteButtonsList.Count; i++)
			{
				ReadingData readingData = _noteManager.AllNotes[i];
				bool unlocked = _noteManager.CollectedNotes.Contains(readingData);

				_noteButtonsList[i].SetReadingData(readingData, unlocked);
			}
		}
		#endregion

		#region Private Methods
		private void CreateIndividualNotes()
		{
			foreach (ReadingData readingData in _noteManager.AllNotes)
			{
				NoteButton noteButton = Instantiate(_noteButton, _content);

				noteButton.SetReadingPanel(_readingPanel);

				_noteButtonsList.Add(noteButton);

				bool unlocked = _noteManager.CollectedNotes.Contains(readingData);

				noteButton.SetReadingData(readingData, unlocked);
			}
		}
		#endregion

	}
}