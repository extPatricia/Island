using UnityEngine;
using System;

public class PlayerSpawn : MonoBehaviour
{    
    #region Properties
	#endregion

	#region Fields
	[SerializeField] private Transform _spawnPoint;
	#endregion

	#region Unity Callbacks
	// Start is called before the first frame update
	void Start()
    {
		if (_spawnPoint == null)
			return;

		transform.SetPositionAndRotation(_spawnPoint.position, _spawnPoint.rotation);
	}
	// Update is called once per frame
	void Update()
	{
	}

	#endregion

	#region Public Methods
	#endregion

	#region Private Methods
	#endregion
   
}
