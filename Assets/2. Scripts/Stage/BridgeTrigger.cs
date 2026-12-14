using Deforestation;
using Deforestation.Recolectables;
using System;
using UnityEngine;

namespace Deforestation.Stage
{
	public class BridgeTrigger : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[Header("Construction")]
		[SerializeField] private float _buildTime = 5f;
		[SerializeField] private int _woodRequired = 20;
		[SerializeField] private int _metalRequired = 5;

		[Header("Bridge Objects")]
		[SerializeField] private GameObject _bridge;
		[SerializeField] private GameObject _rails;
		[SerializeField] private GameObject _collider;

		private Inventory _inventory => GameController.Instance.Inventory;

		private bool _playerInTrigger;
		private bool _canBuild;
		private bool _isBuilt;

		private float _buildTimer;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{
			if (!_playerInTrigger || !_canBuild || _isBuilt)
				return;

			if (Input.GetKey(KeyCode.E))
			{
				_buildTimer += Time.deltaTime;

				GameController.Instance.UIGameController.ShowAntenaProgress(_buildTimer / _buildTime);

				if (_buildTimer >= _buildTime)
				{
					BuildBridge();
				}
			}
			else
			{
				CancelBuild();
			}
		}
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		private void OnTriggerEnter(Collider other)
		{
			if (!other.CompareTag("Player") || _isBuilt)
				return;
			
			_playerInTrigger = true;
			_buildTimer = 0f;

			_canBuild =	_inventory.HasResource(RecolectableType.Wood, _woodRequired) &&	_inventory.HasResource(RecolectableType.Metal, _metalRequired);


			if (!_canBuild)
			{
				GameController.Instance.UIGameController.ShowMessagePuzzle("Need more wood and metal to build the bridge");
			}
			else
			{
				GameController.Instance.UIGameController.ShowMessagePuzzle("Hold [E] to build the bridge");
			}
			
		}

		private void OnTriggerExit(Collider other)
		{
			if (!other.CompareTag("Player"))
				return;

			_playerInTrigger = false;
			_canBuild = false;

			CancelBuild();
			
		}

		private void BuildBridge()
		{
			if (_isBuilt)
				return;

			if (!_inventory.HasResource(RecolectableType.Wood, _woodRequired) || !_inventory.HasResource(RecolectableType.Metal, _metalRequired))
			{
				_canBuild = false;
				CancelBuild();

				GameController.Instance.UIGameController.ShowMessagePuzzle("Not enough resources to build the bridge");
				return;
			}

			_inventory.UseResource(RecolectableType.Wood, 20);
			_inventory.UseResource(RecolectableType.Metal, 5);

			_isBuilt = true;
			_playerInTrigger = false;
			_canBuild = false;
			_buildTimer = 0f;

			GameController.Instance.UIGameController.HideAntenaProgress();

			_bridge.SetActive(true);
			_rails.SetActive(false);
			_collider.SetActive(false);
		}

		private void CancelBuild()
		{
			_buildTimer = 0;

			GameController.Instance.UIGameController.HideAntenaProgress();
		}


		#endregion

	}
}