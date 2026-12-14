using DG.Tweening;
using System;
using UnityEngine;

namespace Deforestation.Interacts
{
	public class BoxInteraction : MonoBehaviour, IInteractable
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private GameObject _boxCover;
		[SerializeField] private GameObject _antennaOther;
		[SerializeField] private GameObject _antenna;

		[SerializeField] private InteractableInfo _interactableInfo;
		[SerializeField] private LockInteraction _lockInteraction;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			if (_antennaOther != null)
				_antennaOther.SetActive(false);

			if (_antenna != null)
				_antenna.SetActive(false);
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
			// The box is locked, do nothing
			if (_lockInteraction != null && !_lockInteraction.IsUnlocked)
			{
				ShakeBox();
				return;
			}

			_antenna.SetActive(true);
			_antennaOther.SetActive(true);

			// Rotate the box cover to open it
			_boxCover.transform.DOLocalRotate(new Vector3(-90, 0, 0), 1.5f).SetEase(Ease.OutBack);
			gameObject.GetComponent<Collider>().enabled = false;
	
		}
		#endregion

		#region Private Methods
		private void ShakeBox()
		{
			GameController.Instance.AudioController.PlayShakeBox();
			transform.DOShakePosition(0.5f, 0.1f, 10, 90, false, true);
		}
		#endregion

	}
}