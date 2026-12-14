using UnityEngine;
using System;
using Deforestation.Interacts;
using Deforestation;
using System.Collections;
using UnityEngine.UIElements;
using DG.Tweening;

namespace Deforestation.Interacts
{
	public enum TowerStairs
	{
		Climb,
		Down
	}
	public class TowerInteraction : MonoBehaviour, IInteractable
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private Transform _target;
		[SerializeField] private Transform _downTarget;
		[SerializeField] private InteractableInfo _interactableInfo;
		[SerializeField] private TowerStairs _type;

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
			if (_type == TowerStairs.Climb)
			{
				//No se puede teletransportar al jugador que tiene el componente CharacterController
				GameController.Instance.TeleportPlayer(_target.position);
			}
			else if (_type == TowerStairs.Down)
			{
				GameController.Instance.TeleportPlayer(_downTarget.position);
			}
		}
		#endregion

		#region Private Methods
		#endregion

	}
}