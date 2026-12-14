using UnityEngine;
using System;
using Deforestation.Transition;

namespace Deforestation.Stage
{

	public class WarehouseExit : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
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
		private void OnTriggerEnter(Collider other)
		{
			if (!other.CompareTag("Player"))
				return;

			GameController.Instance.WarehouseTransitionManager.ExitWarehouse();
		}
		#endregion

	}
}