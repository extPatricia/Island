using UnityEngine;
using System;
using TMPro;
using Deforestation.Recolectables;

namespace Deforestation.Notes
{
	public class NoteTextDisplay : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		private TextMeshPro _noteTitle;
		private TextMeshPro _noteText;
		private Recolectable _recolectable;
		#endregion

		#region Unity Callbacks
		void Awake()
		{
			_noteTitle = GetComponent<TextMeshPro>();
			_noteText = GetComponent<TextMeshPro>();
			_recolectable = GetComponentInParent<Recolectable>();
		}
		// Start is called before the first frame update
		void Start()
		{
			if (_recolectable.ReadingData != null)
			{
				_noteTitle.text = _recolectable.ReadingData.noteTitle;
				_noteText.text = _recolectable.ReadingData.noteText;

				if (_recolectable.ReadingData.font != null)
				{
					_noteText.font = _recolectable.ReadingData.font;
					_noteTitle.font = _recolectable.ReadingData.font;
				}
			}
		}

		// Update is called once per frame
		void Update()
		{

		}
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		#endregion

	}
}
