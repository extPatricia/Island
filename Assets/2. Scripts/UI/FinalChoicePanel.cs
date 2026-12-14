using UnityEngine;
using System;

namespace Deforestation.UI
{
	public enum SamplesDecision
	{
		None,
		Delivered,
		Keep
	}
	public class FinalChoicePanel : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private GameObject panel;

		public SamplesDecision Decision {  get; private set; }
		
		public event Action<SamplesDecision> OnDecisionMade;
		
		public bool HasDecisionMade 
		{ 
			get
			{
				return Decision != SamplesDecision.None;
			}
		}

		private bool _isOpen;
		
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
		public void ShowChoices()
		{
			if (_isOpen || HasDecisionMade)
				return;

			_isOpen = true;
			panel.SetActive(true);

			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			GameController.Instance.PlayerController.enabled = false;
		}

		public void ChooseKeepSamples()
		{
			ChooseDecision(SamplesDecision.Keep);
		}

		public void ChooseDeliverSamples()
		{
			ChooseDecision(SamplesDecision.Delivered);
		}
		#endregion

		#region Private Methods
		private void ChooseDecision(SamplesDecision decision)
		{
			if (!_isOpen || HasDecisionMade)
				return;

			Decision = decision;
			_isOpen = false;

			panel.SetActive(false);

			OnDecisionMade?.Invoke(decision);

		}
		#endregion

	}
}