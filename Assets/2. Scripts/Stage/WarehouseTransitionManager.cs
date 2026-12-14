
using Deforestation;
using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Deforestation.Stage
{

	public class WarehouseTransitionManager : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[Header("Scenes")]
		[SerializeField] private string _gameSceneName = "Game";
		[SerializeField] private string _warehouseSceneName = "Warehouse";

		[Header("Spawn Points")]
		[SerializeField] private string _warehouseSpawnName = "SpawnPlayer";
		[SerializeField] private string _gameSpawnName = "SpawnPointGame";

		[Header("Fade")]
		[SerializeField] private CanvasGroup _fadePanel;
		[SerializeField] private float _fadeDuration = 1f;

		private readonly List<GameObject> _gameObjects = new List<GameObject>();

		private bool _transitioning;
		private LightingController _lightingController;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			DontDestroyOnLoad(gameObject);

			if (_fadePanel != null)
			{
				_fadePanel.alpha = 0f;
				_fadePanel.blocksRaycasts = false;
			}
		}
		#endregion

		#region Public Methods
		public void EnterWarehouse()
		{
			if (_transitioning) return;
			StartCoroutine(EnterWarehouseCoroutine());
		}

		public void ExitWarehouse()
		{
			if (_transitioning) return;
			StartCoroutine(ExitWarehouseCoroutine());
		}
		#endregion

		#region Private Methods
		private IEnumerator EnterWarehouseCoroutine()
		{
			_transitioning = true;
			SetPlayerMovement(false);

			yield return Fade(1f);

			GameController.Instance.LightingController.SetInsideWarehouse(true);

			Scene gameScene = SceneManager.GetSceneByName(_gameSceneName);

			_gameObjects.Clear();

			foreach (GameObject obj in gameScene.GetRootGameObjects())
			{
				if (obj == gameObject) continue;

				_gameObjects.Add(obj);
			}

			foreach (GameObject obj in _gameObjects)
				obj.SetActive(false);

			AsyncOperation loadOperation = SceneManager.LoadSceneAsync(_warehouseSceneName, LoadSceneMode.Additive);

			yield return loadOperation;

			Scene warehouseScene = SceneManager.GetSceneByName(_warehouseSceneName);
			SceneManager.SetActiveScene(warehouseScene);


			Transform spawn = FindSpawnPoint(warehouseScene, _warehouseSpawnName);

			if (spawn != null)
				SetPlayerPosition(spawn);

			yield return Fade(0f);

			_transitioning = false;

			//if (_warehouseDialogue != null)
			//{
			//	_warehouseDialogue.StartWarehouseDialogue();
			//}
			//else
			//{
			//	SetPlayerMovement(true);
			//}
		}

		private IEnumerator ExitWarehouseCoroutine()
		{
			_transitioning = true;
			SetPlayerMovement(false);

			yield return Fade(1f);

			Scene warehouseScene = SceneManager.GetSceneByName(_warehouseSceneName);

			AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(warehouseScene);

			yield return unloadOperation;

			Scene gameScene = SceneManager.GetSceneByName(_gameSceneName);
			SceneManager.SetActiveScene(gameScene);

			foreach (GameObject obj in _gameObjects)
				obj.SetActive(true);

			Transform spawn = FindSpawnPoint(gameScene, _gameSpawnName);

			if (spawn != null)
				SetPlayerPosition(spawn);

			if (_lightingController != null)
				_lightingController.SetInsideWarehouse(false);

			yield return Fade(0f);

			SetPlayerMovement(true);
			_transitioning = false;
		}

		private Transform FindSpawnPoint(Scene scene, string spawnName)
		{
			foreach (GameObject obj in scene.GetRootGameObjects())
			{
				Transform[] children = obj.GetComponentsInChildren<Transform>(true);

				foreach (Transform child in children)
				{
					if (child.name == spawnName)
						return child;
				}
			}

			Debug.LogError("No se ha encontrado el punto de aparición: " + spawnName);
			return null;
		}

		private void SetPlayerPosition(Transform spawn)
		{
			GameController.Instance.CharacterController.enabled = false;

			Transform player = GameController.Instance.CharacterController.transform;
			player.SetPositionAndRotation(spawn.position, spawn.rotation);

			GameController.Instance.CharacterController.enabled = true;
		}

		private void SetPlayerMovement(bool enabled)
		{
			GameController.Instance.PlayerController.enabled = enabled;
			GameController.Instance.CharacterController.enabled = enabled;
		}

		private IEnumerator Fade(float targetAlpha)
		{
			if (_fadePanel == null)
				yield break;

			_fadePanel.blocksRaycasts = true;

			float startAlpha = _fadePanel.alpha;
			float elapsed = 0f;

			while (elapsed < _fadeDuration)
			{
				elapsed += Time.unscaledDeltaTime;

				_fadePanel.alpha = Mathf.Lerp(
					startAlpha,
					targetAlpha,
					elapsed / _fadeDuration
				);

				yield return null;
			}

			_fadePanel.alpha = targetAlpha;
			_fadePanel.blocksRaycasts = targetAlpha > 0f;
		}
		#endregion
	}
}