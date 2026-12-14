using Deforestation.Dialogue;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Deforestation.Notes
{
	[CreateAssetMenu(fileName = "ReadingData", menuName = "Notes/ReadingData")]
	public class ReadingData : ScriptableObject
	{
		public string noteTitle;
		[TextArea(5, 20)]
		public string noteText;

		public TMP_FontAsset font;

	}
}