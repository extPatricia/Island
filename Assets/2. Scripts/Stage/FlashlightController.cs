using Deforestation.Dialogue;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Deforestation.Stage
{
	public class FlashlightController : MonoBehaviour
	{
		#region Properties
		public bool HasFlashlight => _hasFlashlight;
		public bool IsFlashlightOn => _isFlashlightOn;
		#endregion

		#region Fields
		[SerializeField] private DialogueData _flashlightDialogue;
		[SerializeField] private GameObject _flashlightModel;

		private bool _hasFlashlight = false;
		private bool _isFlashlightOn = false;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			_flashlightModel.SetActive(false);
		}
		// Start is called before the first frame update
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{
			if (!_hasFlashlight)
				return;

			if (Input.GetKeyDown(KeyCode.F))
			{
				ToggleFlashlight();
			}
		}
		#endregion

		#region Public Methods
		public void CraftFlashlight()
		{
			if (_hasFlashlight)
				return;

			_hasFlashlight = true;
			SetFlashlight(true);

			GameController.Instance.DialogueManager.StartDialogue(_flashlightDialogue);

		}
		public void ToggleFlashlight()
		{
			if (!_hasFlashlight)
				return;
			
			SetFlashlight(!_isFlashlightOn);
		}

		public void SetFlashlight(bool state)
		{
			if (!_hasFlashlight && state)
				return;
			
			_isFlashlightOn = state;
			_flashlightModel.SetActive(_isFlashlightOn);
		}

		public void DisableFlashlight()
		{
			SetFlashlight(false);
		}
		#endregion

		#region Private Methods
		#endregion

	}
}