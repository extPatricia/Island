using UnityEngine;
using System;
using Deforestation;

public class RainFollow : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[SerializeField] private Vector3 offset = new Vector3(0, 10, 0);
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
	#endregion

	#region Private Methods
	private void LateUpdate()
	{
		if (GameController.Instance == null)
			return;

		Transform followTarget = GameController.Instance.CharacterController.transform;

		transform.position = followTarget.position + offset;
	}
	#endregion

}
