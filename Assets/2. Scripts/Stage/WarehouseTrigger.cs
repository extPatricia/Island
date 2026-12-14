using Deforestation;
using Deforestation.Dialogue;
using Deforestation.Transition;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Deforestation.Stage
{
	public class WarehousExit : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		
		#endregion

		#region Unity Callbacks
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		private void OnTriggerEnter(Collider other)
		{
			if (!other.CompareTag("Player"))
				return;

			GameController.Instance.WarehouseTransitionManager.EnterWarehouse();
		}
		#endregion

	}
}