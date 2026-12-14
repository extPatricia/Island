using System.Collections.Generic;
using UnityEngine;

namespace Deforestation
{
	public class TreeTerrainController : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private GameObject[] _treePrefabs;
		private Dictionary<Terrain, TreeInstance[]> _backup = new Dictionary<Terrain, TreeInstance[]>();
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			foreach (Terrain terrain in Terrain.activeTerrains)
			{
				TreeInstance[] copy =
					(TreeInstance[])terrain.terrainData.treeInstances.Clone();

				_backup.Add(terrain, copy);
			}
		}
		#endregion
		

		#region Public Methods
		public void DestroyTreesInRadius(Vector3 center, float radius)
		{
			Terrain[] terrains = Terrain.activeTerrains;

			foreach (Terrain terrain in terrains)
			{
				TreeInstance[] treeInstances = terrain.terrainData.treeInstances;

				List<TreeInstance> remainingTrees = new();

				for (int i = 0; i < treeInstances.Length; i++)
				{
					Vector3 treeWorldPos = Vector3.Scale(treeInstances[i].position,	terrain.terrainData.size) + terrain.transform.position;
					float distance = Vector3.Distance(center, treeWorldPos);

					if (distance <= radius)
					{
						Instantiate(_treePrefabs[Random.Range(0, _treePrefabs.Length)], treeWorldPos, Quaternion.identity);
					}
					else
					{
						remainingTrees.Add(treeInstances[i]);
					}
				}

				terrain.terrainData.treeInstances =	remainingTrees.ToArray();
				terrain.Flush();
			}
		}
		#endregion

		#region Private Methods
		private void OnApplicationQuit()
		{
			RestoreTrees();
		}

		private void RestoreTrees()
		{
			foreach (var pair in _backup)
			{
				pair.Key.terrainData.treeInstances = pair.Value;
				pair.Key.Flush();
			}
		}
		#endregion

	}
}