using Deforestation;
using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class NightTrigger : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[SerializeField] private LightingController _lightingController;

	private bool _activated;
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
		if (_activated || !other.CompareTag("Player"))
			return;

		_activated = true;
		_lightingController.ActivateNight();
	}
	#endregion

}
