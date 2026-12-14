using Deforestation.Dialogue;
using Deforestation.Interacts;
using DG.Tweening;
using StarterAssets;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Deforestation.Transition
{
	public class WarehouseTransition : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[Header("Warehouse")]
	//	[SerializeField] private GameObject _warehouseContent;
		[SerializeField] private Transform _entryPoint;
		[SerializeField] private Transform _exitPoint;
		[SerializeField] private GameObject _warehouseTrigger;
		[SerializeField] private GameObject _exitWarehouse;

		[Header("Door")]
		[SerializeField] private OpenDoorInteraction _warehouseDoor;

		[Header("Fade")]
		[SerializeField] private CanvasGroup _fadePanel;
		[SerializeField] private float _fadeDuration = 1f;

		[Header("Dialogue")]
		[SerializeField] private DialogueData _entryDialogue;

		[Header("Lighting")]
		[SerializeField] private LightingController _lightingController;

		private bool _transitioning = false;
		#endregion

		#region Unity 
		private void Awake()
		{
			//_warehouseContent.SetActive(false);
			//_warehouseTrigger.SetActive(false);
			//_exitWarehouse.SetActive(false);
			//_fadePanel.alpha = 0f;
			//_fadePanel.blocksRaycasts = false;
		}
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
		//public void TryEnterWarehouse(Collider other)
		//{
		//	Debug.Log("TryEnterWarehouse called");
		//	if (_transitioning || !other.CompareTag("Player"))
		//		return;

		//	StartCoroutine(EnterWarehouse());
		//}

		//public void TryExitWarehouse(Collider other)
		//{
		//	if (_transitioning || !other.CompareTag("Player"))
		//		return;

		//	StartCoroutine(ExitWarehouse());
		//}
		#endregion

		#region Private Methods
	//	private IEnumerator EnterWarehouse()
	//	{
	//		Debug.Log("EnterWarehouse called");
	//		_transitioning = true;

	//		GameController.Instance.CharacterController.enabled = false;
	//		Cursor.lockState = CursorLockMode.None;
	//		Cursor.visible = true;

	//		// Fade to black
	//		yield return StartCoroutine(Fade(1f));

	//		SceneManager.LoadScene("Warehouse");

	//		_lightingController.SetInsideWarehouse(true);

	//		// Active the interior
	//		//_warehouseContent.SetActive(true);

	//		// Desactivate the trigger to prevent re-entry
	//		_warehouseTrigger.SetActive(false);

	//		GameController.Instance.CharacterController.transform.position = _entryPoint.position;
	//		GameController.Instance.CharacterController.transform.rotation = _entryPoint.rotation;

	//		// Close the door
	//		if (_warehouseDoor != null)
	//			_warehouseDoor.CloseForTransition();

	//		// Music warehouse
	//		GameController.Instance.AudioController.SetWarehouseMusic(true);
			
	//		// Fade from black
	//		yield return StartCoroutine(Fade(0f));


	//		// Start the entry dialogue if it exists
	//		if (_entryDialogue != null)
	//		{
	//			GameController.Instance.DialogueManager.OnDialogueEnded += () =>
	//			{
	//				GameController.Instance.CharacterController.enabled = true;
	//				Cursor.lockState = CursorLockMode.Locked;
	//				Cursor.visible = false;
	//			};
	//			GameController.Instance.DialogueManager.StartDialogue(_entryDialogue);
	//		}

	//		_transitioning = false;
	//	}

	//	private IEnumerator ExitWarehouse()
	//	{
	//		_transitioning = true;

	//		GameController.Instance.CharacterController.enabled = false;
	//		Cursor.lockState = CursorLockMode.None;
	//		Cursor.visible = true;

	//		// Fade to black
	//		yield return StartCoroutine(Fade(1f));

	//		_lightingController.SetInsideWarehouse(false);

	//		// Desactive the interior
	//		//_warehouseContent.SetActive(false);

	//		GameController.Instance.CharacterController.transform.position = _exitPoint.position;
	//		GameController.Instance.CharacterController.transform.rotation = _exitPoint.rotation;

	//		// Close the door
	//		if (_warehouseDoor != null)
	//			_warehouseDoor.CloseForTransition();

	//		// Music player
	//		GameController.Instance.AudioController.SetWarehouseMusic(false);	

	//		// Fade from black
	//		yield return StartCoroutine(Fade(0f));

	//		GameController.Instance.CharacterController.enabled = true;
	//		Cursor.lockState = CursorLockMode.Locked;
	//		Cursor.visible = false;

	//		_transitioning = false;
	//	}

	//	private IEnumerator Fade(float targetAlpha)
	//	{
	//		_fadePanel.blocksRaycasts = true;

	//		float startAlpha = _fadePanel.alpha;
	//		float elapsed = 0f;

	//		while (elapsed < _fadeDuration)
	//		{
	//			elapsed += Time.unscaledDeltaTime;

	//			_fadePanel.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / _fadeDuration);

	//			yield return null;
	//		}

	//		_fadePanel.alpha = targetAlpha;
	//		_fadePanel.blocksRaycasts = targetAlpha > 0f;
	//	}
	}
	#endregion
}
