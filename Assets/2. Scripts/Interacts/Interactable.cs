using UnityEngine;
using System;

namespace Deforestation.Interacts
{
	public interface IInteractable
	{
		public void Interact();
		public InteractableInfo GetInfo();
	}


	//Mover a otro archivo
	[System.Serializable]
	public class InteractableInfo
	{
		public string Action;
		public string Type;
	}
}