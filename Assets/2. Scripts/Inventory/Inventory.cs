using Deforestation.Recolectables;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Deforestation.Recolectables
{

	public class Inventory : MonoBehaviour
	{
		#region Properties
		public Dictionary<RecolectableType, int> InventoryStack = new Dictionary<RecolectableType, int>();
		public Action OnInventoryUpdated;
		#endregion

		#region Fields

		#endregion

		#region Unity Callbacks
		private void Start()
		{
		}
		#endregion

		#region Public Methods
		public void AddRecolectable(RecolectableType type, int count)
		{
			if (InventoryStack.ContainsKey(type))
			{
				InventoryStack[type] += count;
			}
			else
			{
				InventoryStack.Add(type, count);
			}
			
			OnInventoryUpdated?.Invoke();

		}

		public bool UseResource (RecolectableType type, int count = 1)
		{
			if (HasResource(type, count))
			{
				InventoryStack[type] -= count;
				OnInventoryUpdated?.Invoke();
				return true;
			}
			else
			{
				Debug.LogWarning($"Not enough {type} in inventory to use.");
			}

			return false;
		}

		public bool HasResource(RecolectableType type, int count = 1)
		{
			if (InventoryStack.ContainsKey(type) && InventoryStack[type] >= count)
				return true;
			return false;
		}
		public bool HasAnyResource()
		{
			foreach (var item in InventoryStack)
			{
				if (item.Key != RecolectableType.Note && item.Value > 0)
					return true;
			}

			return false;
		}
		#endregion

		#region Private Methods
		#endregion

	}
}