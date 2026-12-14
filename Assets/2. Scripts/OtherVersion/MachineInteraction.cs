//using UnityEngine;
//using System;
//using Deforestation.Interacts;
//using Deforestation;
//using System.Collections;

//namespace Deforestation.Interacts
//{
//	public enum MachineInteractionType
//	{
//		Door,
//		Stairs,
//		Machine
//	}

//	public class MachineInteraction : MonoBehaviour, IInteractable
//	{
//		#region Properties
//		#endregion

//		#region Fields
//		[SerializeField] private MachineInteractionType _type;
//		[SerializeField] private Transform _target;
//		[SerializeField] private Transform _closeDoor;
//		[SerializeField] private Transform _playerInside;

//		[SerializeField] private InteractableInfo _interactableInfo;
//		#endregion

//		#region Unity Callbacks
//		// Start is called before the first frame update
//		void Start()
//		{
//		}

//		// Update is called once per frame
//		void Update()
//		{

//		}
//		#endregion

//		#region Public Methods

//		public InteractableInfo GetInfo()
//		{
//			_interactableInfo.Type = _type.ToString();
//			return _interactableInfo;
//		}
//		public void Interact()
//		{
//			if (_type == MachineInteractionType.Door)
//			{
//				StartCoroutine(HandleDoor());
//			}
//			else if (_type == MachineInteractionType.Stairs)
//			{
//				//No se puede teletransportar al jugador que tiene el componente CharacterController
//				GameController.Instance.TeleportPlayer(_target.position);

//			}
//			else if (_type == MachineInteractionType.Machine)
//			{
//				GameController.Instance.MachineMode(true);
//			}
//		}

//		private IEnumerator HandleDoor()
//		{
//			transform.position = _target.position;

//			GameController.Instance.TeleportPlayer(_playerInside.position);

//			// Wait 5 seconds and then close the door
//			yield return new WaitForSeconds(2f);

//			transform.position = _closeDoor.position;
//		}
//		#endregion

//		#region Private Methods
//		#endregion

//	}
//}