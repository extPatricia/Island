
using DG.Tweening;
using System;
using UnityEngine;

namespace Deforestation.Interacts
{
	public class OpenBoxInteracion : MonoBehaviour, IInteractable
	{
		
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private GameObject _boxCover;
		[SerializeField] private GameObject _junkyard;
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

			if (_junkyard != null)
				_junkyard.SetActive(true);

			// Rotate the box cover to open it
			_boxCover.transform.DOLocalRotate(new Vector3(-90, 0, 0), 1.5f).SetEase(Ease.OutBack);
			gameObject.GetComponent<Collider>().enabled = false;
		}
		#endregion

		#region Private Methods
		#endregion

	}
}