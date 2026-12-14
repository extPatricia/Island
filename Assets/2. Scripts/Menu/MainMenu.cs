using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using DG.Tweening;

namespace Deforestation.Menu
{
	public class MainMenu : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private GameObject _panelGame;
		[SerializeField] private CanvasGroup _gameCanvasGroup;
		[SerializeField] private GameObject _panelOptions;
		[SerializeField] private CanvasGroup _optionsCanvasGroup;
		[SerializeField] private GameObject _panelCredits;
		[SerializeField] private CanvasGroup _creditsCanvasGroup;
		#endregion

		#region Unity 
		private void Start()
		{
			Time.timeScale = 1f;

			_panelGame.SetActive(true);
			_panelCredits.SetActive(false);
			_panelOptions.SetActive(false);
		}
		#endregion

		#region Public Methods
		public void NewGame()
		{
			SceneManager.LoadScene("Game");
		}

		public void ExitGame()
		{
			Application.Quit();
		}

		public void OpenOptions()
		{
			_gameCanvasGroup.DOFade(0, 0.3f).OnComplete(() =>
			{
				_panelGame.SetActive(false);

				_panelOptions.SetActive(true);
				_optionsCanvasGroup.alpha = 0;
				_optionsCanvasGroup.DOFade(1, 0.3f);
			});
		}
		public void CloseOptions()
		{

			if (_panelOptions != null)
			{
				_optionsCanvasGroup.DOFade(0, 0.3f).OnComplete(() =>

				{
					_panelOptions.SetActive(false);

					_panelGame.SetActive(true);
					_gameCanvasGroup.alpha = 0;
					_gameCanvasGroup.DOFade(1, 0.3f);
				});
			}

		}


		public void OpenCredits()
		{
			_gameCanvasGroup.DOFade(0, 0.3f).OnComplete(() =>
			{
				_panelGame.SetActive(false);

				_panelCredits.SetActive(true);
				_creditsCanvasGroup.alpha = 0;
				_creditsCanvasGroup.DOFade(1, 0.3f);
			});
		}

		public void CloseCredits()
		{

			if (_panelCredits != null)
			{
				_creditsCanvasGroup.DOFade(0, 0.3f).OnComplete(() =>

				{
					_panelCredits.SetActive(false);

					_panelGame.SetActive(true);
					_gameCanvasGroup.alpha = 0;
					_gameCanvasGroup.DOFade(1, 0.3f);
				});
			}

		}
		#endregion

		#region Private Methods
		#endregion

	}
}