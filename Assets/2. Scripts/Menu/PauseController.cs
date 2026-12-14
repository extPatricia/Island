using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using DG.Tweening;
using Deforestation;
using UnityEngine.Assertions.Must;
using StarterAssets;

namespace Deforestation.Menu
{
	public class PauseController : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		private bool _isPaused = false;

		[SerializeField] private GameObject _panelPause;
		[SerializeField] private CanvasGroup _pauseCanvasGroup;
		[SerializeField] private GameObject _panelOptions;
		[SerializeField] private CanvasGroup _optionsCanvasGroup;
		//[SerializeField] private GameObject _panelInteraction;
		#endregion

		#region Unity 
		private void Start()
		{
			_panelPause.SetActive(false);
			_panelOptions.SetActive(false);
		}

		private void Update()
		{
			if (FinalCinematicVideo.IsVideoPlaying)
				return;

			if (Input.GetKeyUp(KeyCode.P))
			{
				if (_isPaused)
					ResumeGame();
				else
					PauseGame();
			}

		}
		#endregion

		#region Public Methods
		public void ResumeGame()
		{
			_isPaused = false;
			GameController.Instance.DialogueManager.ResumeDialogue();

			Time.timeScale = 1f;

			_panelPause.SetActive(false);
			_panelOptions.SetActive(false);

			GameController.Instance.PlayerController.enabled = true;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			
		}

		public void PauseGame()
		{
			_isPaused = true;
			
			GameController.Instance.DialogueManager.PauseDialogue();
			GameController.Instance.UIGameController.CloseAllPanels();

			_panelPause.SetActive(true);

			Time.timeScale = 0f;

			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;

			GameController.Instance.PlayerController.enabled = false;
		}

		public void MainMenuScene()
		{
			_isPaused = false;

			_pauseCanvasGroup.DOKill();
			_optionsCanvasGroup.DOKill();

			Time.timeScale = 1f;

			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;

			SceneManager.sceneLoaded += OnMenuLoaded;
			SceneManager.LoadScene("Menu", LoadSceneMode.Single);
		}

		public void ExitGame()
		{
			Application.Quit();
		}

		public void OpenOptions()
		{
			_pauseCanvasGroup.DOFade(0, 0.3f).SetUpdate(true).OnComplete(() =>
			{
				_panelPause.SetActive(false);

				_panelOptions.SetActive(true);
				_optionsCanvasGroup.alpha = 0;
				_optionsCanvasGroup.DOFade(1, 0.3f).SetUpdate(true);
			});
		}
		public void CloseOptions()
		{

			if (_panelOptions != null)
			{
				_optionsCanvasGroup.DOFade(0, 0.3f).SetUpdate(true).OnComplete(() =>

				{
					_panelOptions.SetActive(false);

					_panelPause.SetActive(true);
					_pauseCanvasGroup.alpha = 0;
					_pauseCanvasGroup.DOFade(1, 0.3f).SetUpdate(true);
				});
			}

		}
		#endregion

		#region Private Methods
		private void OnMenuLoaded(Scene scene, LoadSceneMode mode)
		{
			if (scene.name == "Menu")
			{
				SceneManager.sceneLoaded -= OnMenuLoaded;

				if (PersistentGame.Instance != null)
					PersistentGame.Instance.EndGame();
			}
		}
		#endregion

	}
}