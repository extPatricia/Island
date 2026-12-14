using Deforestation.Dialogue;
using Deforestation.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Deforestation.Dinosaurs
{
	public class WaveManager : MonoBehaviour
	{
		#region Properties
		public static WaveManager Instance { get; private set; }
		#endregion

		#region Fields
		[SerializeField] private GameObject[] _enemiesPrefabs;
		[SerializeField] private Transform[] _spawnPoints;
		[SerializeField] private float _spawnInterval = 2f;
		[SerializeField] private int _enemiesPerWave = 5;

		[Header("Final")]
		[SerializeField] private DialogueData _assemblySecondDialogue;
		[SerializeField] private FinalChoicePanel finalChoicePanel;

		private bool _waveStarted;
		private int _enemiesAlive;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			Instance = this;
		}

		// Update is called once per frame
		void Update()
		{

		}
		#endregion

		#region Public Methods
		public void StartWave()
		{
			if (!_waveStarted)
			{
				_waveStarted = true;
				StartCoroutine(SpawnEnemies());
			}
		}

		public void EnemyDead()
		{
			_enemiesAlive--;

			if (_enemiesAlive <= 0)
			{
				GameController.Instance.DialogueManager.OnDialogueEnded += OnFinalDialogueEnded;
				GameController.Instance.DialogueManager.StartDialogue(_assemblySecondDialogue);
			}
		}
		#endregion

		#region Private Methods
		private IEnumerator SpawnEnemies()
		{
			for (int i = 0; i < _enemiesPerWave; i++)
			{
				int spawnIndex = UnityEngine.Random.Range(0, _spawnPoints.Length);
				int enemyIndex = UnityEngine.Random.Range(0, _enemiesPrefabs.Length);

				Instantiate(_enemiesPrefabs[enemyIndex], _spawnPoints[spawnIndex].position, Quaternion.identity);

				_enemiesAlive++;

				yield return new WaitForSeconds(_spawnInterval);
			}
		}

		private void OnFinalDialogueEnded()
		{
			GameController.Instance.DialogueManager.OnDialogueEnded -= OnFinalDialogueEnded;

			finalChoicePanel.ShowChoices();
		}
		#endregion

	}
}