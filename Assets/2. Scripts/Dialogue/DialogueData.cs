using UnityEngine;
using System;
using System.Collections.Generic;

namespace Deforestation.Dialogue
{

	public enum SpeakerType
	{
		CENTRAL,
		HX07,
		PILOT,
		SYSTEM,
		ME
	}

	[CreateAssetMenu(fileName = "DialogueData", menuName = "Dialogue/DialogueData")]
	public class DialogueData : ScriptableObject
	{
		public AudioClip dialogueAudio;

		[System.Serializable]
		public class DialogueLine
		{
			//public SpeakerType Speaker;
			[TextArea(3, 10)]
			public string lineText;

			[Tooltip("Second in which the line appears")]
			[Min(0)]
			public float startTime;

			[Tooltip("Second in which the line disappears")]
			[Min(0)]
			public float endTime;


		}

		public List<DialogueLine> dialogueLines = new List<DialogueLine>();

	}
} 