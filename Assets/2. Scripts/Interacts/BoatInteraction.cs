using UnityEngine;
using System;
using Deforestation;

namespace Deforestation.Interacts
{
	public class BoatInteraction : MonoBehaviour, IInteractable
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private Transform _target;
		[SerializeField] private InteractableInfo _interactableInfo;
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
		public InteractableInfo GetInfo()
		{
			return _interactableInfo;
		}

		public void Interact()
		{
			GameController.Instance.TeleportPlayer(_target.position);
		}
		#endregion

		#region Private Methods
		#endregion

	}
}