using System;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Deforestation
{

	[RequireComponent(typeof(HealthSystem))]
	public class Rock : MonoBehaviour
	{
		#region Properties
		public bool RequireReinforcedDrill => _requireReinforcedDrill;
		#endregion

		#region Fields
		[Header("Prefabs")]
		[SerializeField] private GameObject [] _crystalPrefab;
		[SerializeField] private GameObject [] _rockPrefab;

		[Header("Settings")]
		[SerializeField] private float _spawnRadius = 2f;
		[SerializeField] private int _maxSpawnCount = 2; // maximo de objetos a spawnear al destruir la roca

		[SerializeField] private bool _requireReinforcedDrill = false;

		private HealthSystem _healthSystem;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			_healthSystem = GetComponent<HealthSystem>();
			_healthSystem.OnDeath += DestroyRock;
		}
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		private void DestroyRock()
		{
			int count = Random.Range(1, _maxSpawnCount + 1);

			for (int i = 0; i < count; i++)
			{
				float spawnChance = Random.value;
				if (spawnChance < 0.75f)
				{
					SpawnObjects(_rockPrefab);
				}
				else
				{
					SpawnObjects(_crystalPrefab);
				}
			}

			Destroy(gameObject);
		}

		private void SpawnObjects(GameObject[] objectsToSpawn)
		{
			int count = Random.Range(1, _maxSpawnCount + 1);

			Collider collider = GetComponent<Collider>();
			Bounds bounds = collider.bounds;

			Vector3 spawnPosition = bounds.center + Random.insideUnitSphere * _spawnRadius;
			spawnPosition.y = bounds.max.y; // Asegura que el objeto spawnee en la parte superior de la roca

			GameObject prefab = objectsToSpawn[Random.Range(0, objectsToSpawn.Length)];

			GameObject obj = Instantiate(prefab, spawnPosition, Random.rotation);
			obj.GetComponent<Rigidbody>().AddForce(Vector3.down * 2f, ForceMode.Impulse);

		}

		#endregion

	}
}