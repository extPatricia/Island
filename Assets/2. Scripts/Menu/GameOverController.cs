using Deforestation;
using Deforestation.Recolectables;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Deforestation.Menu
{
	public class GameOverController : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private TextMeshProUGUI _gameOverText;
		[SerializeField] private GameObject _gameOverPanel;

		[Header("Resources")]
		[SerializeField] private TextMeshProUGUI _recordText;
		[SerializeField] private TextMeshProUGUI _serumText;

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
		public void ShowGameOver(string text)
		{
			GameController.Instance.DialogueManager.StopCurrentDialogue();

			GameController.Instance.AudioController.SetMusicGameOver();

			UpdateResources();

			_gameOverPanel.SetActive(true);
			_gameOverText.text = text;

			Time.timeScale = 0f;

			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}


		public void UpdateResources()
		{
			Inventory inventory = GameController.Instance.Inventory;

			if (inventory.InventoryStack.ContainsKey(RecolectableType.Note))
			{
				_recordText.text = inventory.InventoryStack[RecolectableType.Note].ToString();
			}
			else
			{
				_recordText.text = "0";
			}

			if (inventory.InventoryStack.ContainsKey(RecolectableType.Serum))
			{
				_serumText.text = inventory.InventoryStack[RecolectableType.Serum].ToString();
			}
			else
			{
				_serumText.text = "0";
			}

		}

		public void MainMenu()
		{
			Time.timeScale = 1f;

			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;

			SceneManager.sceneLoaded += OnMenuLoaded;
			SceneManager.LoadScene("Menu", LoadSceneMode.Single);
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