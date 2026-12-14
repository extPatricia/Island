using UnityEngine;
using System;

public class InteractableGlow : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[Header("Glow Settings")]
	[SerializeField] private Color _glowColor = Color.cyan;
	[SerializeField] private float _lightIntensity = 1.5f;
	[SerializeField] private float _lightRange = 2f;
	[SerializeField] private float _pulseSpeed = 1f;
	[SerializeField] private float _pulseAmount = 0.3f;

	private Light _glowLight;
	private float _initialIntensity;

	#endregion

	#region Unity Callbacks
	// Start is called before the first frame update
	void Start()
    {
		CreateGlow();
	}

    // Update is called once per frame
    void Update()
    {
		if (_glowLight == null)
			return;

		float pulse = Mathf.Sin(Time.time * _pulseSpeed) * _pulseAmount;

		_glowLight.intensity = _initialIntensity + pulse;
	}
	#endregion

	#region Public Methods
	#endregion

	#region Private Methods
	private void CreateGlow()
	{
		Renderer[] renderers = GetComponentsInChildren<Renderer>();

		if (renderers.Length == 0)
			return;

		Bounds bounds = renderers[0].bounds;

		foreach (Renderer renderer in renderers)
		{
			bounds.Encapsulate(renderer.bounds);
		}

		GameObject lightObject = new GameObject("InteractableGlowLight");

		lightObject.transform.SetParent(transform, false);

		lightObject.transform.position = bounds.center + Vector3.up * 0.2f;

		_glowLight = lightObject.AddComponent<Light>();

		_glowLight.type = LightType.Point;
		_glowLight.color = _glowColor;
		_glowLight.intensity = _lightIntensity;
		_glowLight.range = _lightRange;
		_glowLight.shadows = LightShadows.None;

		_initialIntensity = _lightIntensity;
	}
	#endregion

}
