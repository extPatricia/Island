using UnityEngine;
using System;
using Deforestation.UI;
using UnityEngine.Playables;

namespace Deforestation.Dialogue
{
	public class FinalEndingDialogue : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private FinalChoicePanel _choicePanel;
		[SerializeField] private DialogueData _keepSamples;
		[SerializeField] private DialogueData _deliveredSamples;
		[SerializeField] private FinalCinematicVideo _finalCinematicVideo;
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
		#endregion

		#region Private Methods
		private void OnEnable()
		{
			if (_choicePanel != null)
				_choicePanel.OnDecisionMade += HandleDecision;
		}

		private void OnDisable()
		{
			if (_choicePanel != null)
				_choicePanel.OnDecisionMade -= HandleDecision;
		}

		private void HandleDecision(SamplesDecision decision)
		{
			switch (decision)
			{
				case SamplesDecision.Delivered:
					_finalCinematicVideo.PlayVideo(SamplesDecision.Delivered);
					break;
				case SamplesDecision.Keep:
					_finalCinematicVideo.PlayVideo(SamplesDecision.Keep);
					break;
			}
		}
		#endregion

	}
}