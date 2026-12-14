using UnityEngine;
using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;



#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Deforestation.Stage
{

	public class ResourceSpawner : MonoBehaviour
	{
		#region Properties
		[System.Serializable]
		public class ResourceEntry
		{
			public string resourceName;
			public GameObject prefab;
			[Min(0)] public int amount = 10;
		}

		#endregion

		#region Fields
		[Header("Resources")]
		[SerializeField] private List<ResourceEntry> _resources = new();

		[Header("Spawn Area")]
		[SerializeField] private List<BoxCollider> _spawnAreas = new();
		[SerializeField] private LayerMask _groundLayer;
		[SerializeField] private float _raycastHeight = 20f;
		[SerializeField] private float _groundOffset = 0.2f;

		[Header("Distribution")]
		[SerializeField] private float _minDistance = 2f;
		[SerializeField] private int _seed = 12345;
		[SerializeField] private int _maxAttempts = 30;

		[Header("Generated Objects")]
		[SerializeField] private Transform _generatedParent;

		private readonly List<Vector3> _positions = new();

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
#if UNITY_EDITOR

		[ContextMenu("Generate Resources")]
		public void GenerateResources()
		{
			if (_spawnAreas == null || _spawnAreas.Count == 0)
			{
				return;
			}

			if (_generatedParent == null)
			{
				GameObject parent = new GameObject("Generated Resources");
				Undo.RegisterCreatedObjectUndo(parent, "Create Resources Parent");
				parent.transform.SetParent(transform);
				_generatedParent = parent.transform;
			}

			ClearResources();

			_positions.Clear();

			Random.State previousState = Random.state;
			Random.InitState(_seed);

			foreach (ResourceEntry resource in _resources)
			{
				if (resource.prefab == null)
					continue;

				int generated = 0;
				int attempts = 0;

				while (generated < resource.amount && attempts < resource.amount * _maxAttempts)
				{
					attempts++;

					BoxCollider area = _spawnAreas[Random.Range(0, _spawnAreas.Count)];

					if (area == null)
						continue;

					Bounds bounds = area.bounds;

					float x = Random.Range(bounds.min.x, bounds.max.x);
					float z = Random.Range(bounds.min.z, bounds.max.z);

					Vector3 origin = new Vector3(x, bounds.max.y + _raycastHeight, z);

					if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, bounds.size.y + _raycastHeight * 2f,	_groundLayer, QueryTriggerInteraction.Ignore))
					{
						continue;
					}

					Vector3 position = hit.point + Vector3.up * _groundOffset;

					if (!HasEnoughDistance(position))
						continue;

					GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(resource.prefab, gameObject.scene);

					Undo.RegisterCreatedObjectUndo(instance, "Generate Resource");

					instance.transform.SetParent(_generatedParent, true);
					instance.transform.position = position;
					instance.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

					_positions.Add(position);
					generated++;
				}
			}

			Random.state = previousState;
			Debug.Log("Resource generation completed.");
		}

		[ContextMenu("Clear Generated Resources")]
		public void ClearResources()
		{
			if (_generatedParent == null)
				return;

			for (int i = _generatedParent.childCount - 1; i >= 0; i--)
			{
				Undo.DestroyObjectImmediate(_generatedParent.GetChild(i).gameObject);
			}
		}

		private bool HasEnoughDistance(Vector3 position)
		{
			foreach (Vector3 existingPosition in _positions)
			{
				if (Vector3.Distance(position, existingPosition) < _minDistance)
					return false;
			}

			return true;
		}

#endif

		#endregion

		#region Private Methods
		private void OnDrawGizmosSelected()
		{
			if (_spawnAreas == null)
				return;

			Gizmos.color = Color.green;
			foreach (BoxCollider area in _spawnAreas)
			{
				if (area == null)
					continue;

				Gizmos.DrawWireCube(area.bounds.center, area.bounds.size);
			}
		}
		#endregion

	}
}