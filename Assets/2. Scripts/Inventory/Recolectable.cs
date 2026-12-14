using Deforestation.Dialogue;
using Deforestation.Interacts;
using Deforestation.Notes;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Deforestation.Recolectables
{
	public enum RecolectableType
	{
		Wood,
		Rock,
		CrystalGreen,
		CrystalBlue,
		CrystalPurple,
		Note,
		Serum,
		Metal,
		Key1,
		Key2,
		KeyCard,
		Antenna,
		Axe,
		Gears
	}
	public class Recolectable : MonoBehaviour, IInteractable
	{
		
		#region Properties
		[field: SerializeField] public int Count { get; set; }
		[field: SerializeField] public RecolectableType Type { get; set; }
		public ReadingData ReadingData => _readingData;
		public DialogueData DialogueData => _dialogueData;
		#endregion

		#region Fields
		[SerializeField] private InteractableInfo _interactableInfo;
		[SerializeField] private ReadingData _readingData;
		[SerializeField] private DialogueData _dialogueData;

		[SerializeField] private TextMeshPro _textNote;
		[SerializeField] private TextMeshPro _titleNote;

		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			if (Type == RecolectableType.Note && _readingData != null)
			{
				_textNote.text = _readingData.noteText;
				_titleNote.text = _readingData.noteTitle;
			}
		}

		// Update is called once per frame
		void Update()
		{

		}
		#endregion

		#region Public Methods
		public InteractableInfo GetInfo()
		{
			if (_interactableInfo.Type.Equals("")) 
			{
				_interactableInfo.Type = Type.ToString();
			}
			else
			{
				return _interactableInfo;
			}
				
			return _interactableInfo;
		}

		public void Interact()
		{
			GameController.Instance.AudioController.ItemRecolectable();
			Destroy(gameObject);
		}

		#endregion

		#region Private Methods
		#endregion

	}

}