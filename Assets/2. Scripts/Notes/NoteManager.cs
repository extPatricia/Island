using UnityEngine;
using System;
using System.Collections.Generic;

namespace Deforestation.Notes
{
	public class NoteManager : MonoBehaviour
	{
		#region Properties
		//Panel can access the list of collected notes but cannot modify it directly
		public IReadOnlyList<ReadingData> CollectedNotes => _collectedNotes;
		public IReadOnlyList<ReadingData> AllNotes => _allNotes;
		#endregion

		#region Fields
		[SerializeField] private List<ReadingData> _allNotes = new List<ReadingData>();
		private List<ReadingData> _collectedNotes = new List<ReadingData>();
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
		public void AddNote(ReadingData note)
		{
			if (note == null)
				return;

			if (!_collectedNotes.Contains(note))
			{
				_collectedNotes.Add(note);
			}
		}
		#endregion

		#region Private Methods
		#endregion

	}
}