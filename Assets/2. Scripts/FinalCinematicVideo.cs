using Deforestation.Stage;
using Deforestation.Transition;
using Deforestation.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Deforestation
{
	public class FinalCinematicVideo : MonoBehaviour
	{
		#region Properties
		public static bool IsVideoPlaying { get; private set; } = false;
		#endregion

		#region Fields
		[SerializeField] private VideoPlayer _videoDeliverSamples;
		[SerializeField] private VideoPlayer _videoKeepSamples;
		[SerializeField] private GameObject _videoPanel;

		private readonly List<AudioSource> pausedSounds = new List<AudioSource>();

		private bool _endingStarted;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			if (_videoPanel != null)
				_videoPanel.SetActive(false);

			ConfigureVideo(_videoDeliverSamples);
			ConfigureVideo(_videoKeepSamples);
			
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
		public void PlayVideo(SamplesDecision decision)
		{
			if (_endingStarted)
				return;

			IsVideoPlaying = true;
			_endingStarted = true;

			// Pause all game
			Time.timeScale = 0f;

			PauseGameSounds();
			
			switch (decision)
			{
				case SamplesDecision.Delivered:
					if (_videoDeliverSamples != null)
					{
						_videoPanel.SetActive(true);
						_videoDeliverSamples.Play();
					}
					break;
				case SamplesDecision.Keep:
					if (_videoKeepSamples != null)
					{
						_videoPanel.SetActive(true);
						_videoKeepSamples.Play();
					}
					break;
				default:
					Debug.LogWarning("Invalid decision for video playback.");
					break;
			}
		}
		#endregion

		#region Private Methods
		private void OnDestroy()
		{
			if (_videoDeliverSamples != null)
				_videoDeliverSamples.loopPointReached -= OnVideoFinished;
			if (_videoKeepSamples != null)
				_videoKeepSamples.loopPointReached -= OnVideoFinished;
		}

		private void ConfigureVideo(VideoPlayer videoPlayer)
		{
			if (videoPlayer == null)
				return;

			videoPlayer.playOnAwake = false;
			videoPlayer.isLooping = false;

			videoPlayer.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;

			videoPlayer.Stop();
			videoPlayer.loopPointReached += OnVideoFinished;
			
		}
		private void PauseGameSounds()
		{
			pausedSounds.Clear();

			AudioSource[] sources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);

			foreach (AudioSource source in sources)
			{
				if (source == null || !source.isPlaying)
					continue;

				source.Pause();
				pausedSounds.Add(source);
			}
		}

		private void OnVideoFinished(VideoPlayer source)
		{
			if (!_endingStarted)
				return;

			Time.timeScale = 1f;

			_videoPanel.SetActive(false);

			SceneManager.sceneLoaded += OnMenuLoaded;
			SceneManager.LoadScene("Menu", LoadSceneMode.Single);
		}

		private void OnMenuLoaded(Scene scene, LoadSceneMode mode)
		{
			if (scene.name == "Menu")
			{
				SceneManager.sceneLoaded -= OnMenuLoaded;

				if (PersistentGame.Instance != null)
					PersistentGame.Instance.EndGame();
			}
		}
		#endregion

	}
}