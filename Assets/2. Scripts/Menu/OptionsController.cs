using UnityEngine;
using System;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

namespace Deforestation.Audio
{

	public class OptionsController : MonoBehaviour
	{
		const float MAX_VOLUME = 0.2f;

		#region Properties
		#endregion

		#region Fields
		[Header("Music")]
		[SerializeField] private AudioSource _music;
		[SerializeField] private Slider _musicSlider;

		//[Header("Resolution")]
		//private Resolution[] _resolutions;
		//[SerializeField] private TMP_Dropdown _resolutionDropdown;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			_musicSlider.value = _music.volume;
			_musicSlider.onValueChanged.AddListener(MusicVolumeChange);

			//_resolutions = new Resolution[] {
			//	new Resolution {width = 1920, height = 1080},
			//	new Resolution {width = 1280, height = 720}
			//};
		}


		// Update is called once per frame
		void Update()
		{

		}
		#endregion

		#region Public Methods
		//public void ChangeResolution()
		//{
		//	Resolution resolution = _resolutions[_resolutionDropdown.value];
		//	Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);		
		//}
		#endregion

		#region Private Methods
		private void MusicVolumeChange(float value)
		{
			_music.volume = value;
		}

		#endregion

	}
}