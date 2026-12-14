using Deforestation.Interacts;
using Deforestation.Recolectables;
using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Deforestation

{
	[RequireComponent(typeof(HealthSystem))]
	public class TreeInteraction : MonoBehaviour, IInteractable
	{
		#region Properties
		public HealthSystem HealthSystem => _healthSystem;
		#endregion

		#region Fields
		[SerializeField] private GameObject[] _treePrefab;
		[SerializeField] private InteractableInfo _interactableInfo;
		[SerializeField] private float _damagePerInteraction = 5f;
		private HealthSystem _healthSystem;

		private Inventory _inventory => GameController.Instance.Inventory;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			_healthSystem = GetComponent<HealthSystem>();
			_healthSystem.OnDeath += DestroyTree;
		}
		#endregion

		#region Public Methods
		public InteractableInfo GetInfo()
		{
			GameController.Instance.SetCurrentTree(this);

			GameController.Instance.UIGameController.UpdateUITreeHealth(_healthSystem.CurrentHealth);

			return _interactableInfo;

		}

		public void Interact()
		{
			if (_inventory.HasResource(RecolectableType.Axe, 1))
			{
				_healthSystem.TakeDamage(_damagePerInteraction);
				GameController.Instance.AudioController.CutDownTreeSound();
			}
			else
			{
				GameController.Instance.UIGameController.ShowMessagePuzzle("You need an axe to cut down this tree");
			}
		}
		#endregion

		#region Private Methods
		private void DestroyTree()
		{
			Instantiate(_treePrefab[Random.Range(0, _treePrefab.Length)], transform.position, Quaternion.identity);

			Destroy(gameObject);
		}
		#endregion

	}
}
