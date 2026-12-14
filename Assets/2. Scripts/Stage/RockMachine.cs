using UnityEngine;
using System;
using Deforestation;

public class RockMachine : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	private bool _messageShown;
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
	private void OnTriggerEnter(Collider other)
	{
		if (_messageShown) return;

		if (other.CompareTag("Player"))
		{
			GameController.Instance.UIGameController.ShowMessagePuzzle("HX-07 necesita una mejora para destruir estas rocas.");
			_messageShown = true;
		}

	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			_messageShown = false;
		}
	}
	#endregion

}
