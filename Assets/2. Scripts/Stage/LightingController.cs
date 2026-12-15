using Deforestation;
using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class LightingController : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[Header("Lighting")]
	[SerializeField] private Volume _postNightVolume;
	[SerializeField] private Light _sun;
	[SerializeField] private float _nightSunIntensity = 0.3f;
	[SerializeField] private float _lightingDuration = 10f;

	[Header("Rain")]
	[SerializeField] private ParticleSystem _rainParticleSystem;
	[SerializeField] private float _rainDelay = 5f;

	[Header("Street Lights")]
	[SerializeField] private Transform _streetLightsRoot;

	private Light[] _streetLights;

	private float _originalSunIntensity;
	private float _originalWarehouseVolumeWeight;

	private Coroutine _rainCoroutine;

	private bool _nightActivated;
	private bool _insideWarehouse;
	#endregion

	#region Unity Callbacks
	private void Awake()
	{
		if (_postNightVolume != null)
			_postNightVolume.weight = 0f;

		if (_rainParticleSystem != null)
			_rainParticleSystem.Stop();

		if (_sun != null)
			_originalSunIntensity = _sun.intensity;

		if (_streetLightsRoot != null)
		{
			_streetLights = _streetLightsRoot.GetComponentsInChildren<Light>(true);
			SetStreetLights(false);
		}
	}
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
	public void ActivateNight()
	{
		if (_nightActivated)
			return;

		_nightActivated = true;

		SetStreetLights(true);

		// Lighting effect
		if (_sun != null)
		{
			_sun.DOKill();

			DOTween.To(
				() => _sun.intensity,
				x => _sun.intensity = x,
				_nightSunIntensity,
				_lightingDuration
			);
		}

		if (_postNightVolume != null)
		{
			_postNightVolume.DOKill();

			DOTween.To(
				() => _postNightVolume.weight,
				x => _postNightVolume.weight = x,
				1f,
				_lightingDuration
			);
		}

		if (!_insideWarehouse)
			StartRainDelay();
	}

	public void SetInsideWarehouse(bool inside)
	{
		if (_insideWarehouse == inside)
			return;

		_insideWarehouse = inside;

		StopRain();

		if (_postNightVolume != null)
		{
			_postNightVolume.DOKill();

			float targetWeight = inside ? 0f : 1f;

			DOTween.To(
				() => _postNightVolume.weight,
				x => _postNightVolume.weight = x,
				targetWeight,
				2f
			);
		}


		//if (inside)
		//{
		//	// Detener la lluvia y su sonido.
		//	StopRain();
		//}
		//else if (_nightActivated)
		//{
		//	// Al volver a Game, recuperar la lluvia si ya era de noche.
		//	StartRainDelay();
		//}
	}
	#endregion

	#region Private Methods
	private void StartRainDelay()
	{
		StopRain();

		if (_rainParticleSystem == null) return;

		_rainCoroutine = StartCoroutine(StartRainAfterDelay());
	}

	private IEnumerator StartRainAfterDelay()
	{
		yield return new WaitForSeconds(_rainDelay);

		if (!_insideWarehouse && _nightActivated)
		{
			Debug.Log("Starting rain particle system");
			_rainParticleSystem.Play();
			GameController.Instance.AudioController.PlayRain();
		}

		_rainCoroutine = null;
	}

	private void StopRain()
	{
		if (_rainCoroutine != null)
		{
			StopCoroutine(_rainCoroutine);
			_rainCoroutine = null;
		}

		if (_rainParticleSystem != null)
			_rainParticleSystem.Stop();

		if (GameController.Instance != null && GameController.Instance.AudioController != null)
		{
			GameController.Instance.AudioController.StopRain();
		}
	}

	private void SetStreetLights(bool state)
	{
		if (_streetLights == null)
			return;

		foreach (Light light in _streetLights)
		{
			if (light != null)
				light.enabled = state;
		}
	}
	#endregion

}
