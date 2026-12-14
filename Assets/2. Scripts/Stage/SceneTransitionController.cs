using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

public class SceneTransitionController : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[Header("Player")]
	[SerializeField] private Transform _player;

	[Header("Scenes")]
	[SerializeField] private string _gameScene = "Game";
	[SerializeField] private string _warehouseScene = "Warehouse";

	[Header("Spawn Points")]
	[SerializeField] private string _gameSpawnPoint = "SpawnPointGame";
	[SerializeField] private string _warehouseSpawnPoint = "SpawnPointWarehouse";
	#endregion

	#region Unity Callbacks
	private void Awake()
	{
		DontDestroyOnLoad(gameObject);
	}

	private void OnEnable()
	{
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnDisable()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	#endregion

	#region Public Methods
	public void EnterWarehouse()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene(_warehouseScene);
	}

	// Volver a Game
	public void ReturnToGame()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene(_gameScene);
	}


	#endregion

	#region Private Methods
	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		string spawnName = "";

		if (scene.name == _gameScene)
			spawnName = _gameSpawnPoint;

		else if (scene.name == _warehouseScene)
			spawnName = _warehouseSpawnPoint;

		if (string.IsNullOrEmpty(spawnName))
			return;

		Transform spawn = FindSpawnPoint(scene, spawnName);

		if (spawn == null)
		{
			Debug.LogError("No se encuentra el SpawnPoint: " + spawnName);
			return;
		}

		CharacterController characterController =
			_player.GetComponent<CharacterController>();

		if (characterController != null)
			characterController.enabled = false;

		_player.SetPositionAndRotation(spawn.position, spawn.rotation);

		if (characterController != null)
			characterController.enabled = true;

		Debug.Log("Jugador colocado en: " + spawnName);
	}

	private Transform FindSpawnPoint(Scene scene, string spawnName)
	{
		foreach (GameObject root in scene.GetRootGameObjects())
		{
			Transform[] transforms =
				root.GetComponentsInChildren<Transform>(true);

			foreach (Transform t in transforms)
			{
				if (t.name == spawnName)
					return t;
			}
		}

		return null;
	}
	#endregion

}
