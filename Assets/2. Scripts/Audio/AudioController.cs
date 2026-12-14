using UnityEngine;
using System;
using DG.Tweening;
using UnityEngine.SceneManagement;

namespace Deforestation.Audio
{
	public class AudioController : MonoBehaviour
	{
		const float MAX_VOLUME = 0.2f;

		#region Properties
		#endregion

		#region Fields
		[Header("FX")]
		[SerializeField] private AudioSource _steps;
		[SerializeField] private AudioSource _shoot;
		[SerializeField] private AudioSource _turnOff;
		[SerializeField] private AudioSource _machineOn;
		[SerializeField] private AudioSource _playerHurt;
		[SerializeField] private AudioSource _playerHeal;
		[SerializeField] private AudioSource _itemRecolectable;
		[SerializeField] private AudioSource _radio;
		[SerializeField] private AudioSource _shakeBox;
		[SerializeField] private AudioSource _openLock;
		[SerializeField] private AudioSource _openDoorWarehouse;
		[SerializeField] private AudioSource _cutDownTree;
		[SerializeField] private AudioSource _interferenceRadio;
		[SerializeField] private AudioSource _underWater;
		[SerializeField] private AudioSource _rain;
		[SerializeField] private AudioSource _puzzleGears;
		[SerializeField] private AudioSource _correctGear;
		[SerializeField] private AudioSource _siren;
		[SerializeField] private AudioSource _laser;

		[Header("Music")]
		[SerializeField] private AudioSource _musicMachine;
		[SerializeField] private AudioSource _musicPlayer;
		[SerializeField] private AudioSource _musicGameOver;
		[SerializeField] private AudioSource _musicWarehouse;

		private bool _isInWarehouse = false;
		private bool _isMachineMode = false;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			GameController.Instance.OnMachineModeChanged += SetMusicState;
			//GameController.Instance.OnMachineDriveEffect += SetMachineDriveEffect;

		}

		// Start is called before the first frame update
		void Start()
		{
			UpdateMusic();	
		}

		// Update is called once per frame
		void Update()
		{

		}
		#endregion

		#region Public Methods
		public void SetWarehouseMusic(bool insideWarehouse)
		{
			_isInWarehouse = insideWarehouse;
			UpdateMusic();
		}
		#endregion

		#region Private Methods
		private void SetMusicState(bool machineMode)
		{
			_isMachineMode = machineMode;
			UpdateMusic();
		}

		private void UpdateMusic()
		{
			AudioSource targetMusic;

			if (_isInWarehouse)
			{
				targetMusic = _musicWarehouse;
			}
			else if (_isMachineMode)
			{
				targetMusic = _musicMachine;
			}
			else
			{
				targetMusic = _musicPlayer;
			}

			CrossFadeMusic(targetMusic);
		}

		private void CrossFadeMusic(AudioSource target)
		{
			AudioSource[] musicSources = {
				_musicPlayer, 
				_musicMachine, 
				_musicWarehouse,	
				_musicGameOver
			};

			foreach (AudioSource source in musicSources)
			{
				if (source == null)
					continue;

				source.DOKill();

				if (source == target)
				{
					if (!source.isPlaying)
					{
						source.volume = 0f;
						source.Play();
					}

					source.DOFade(MAX_VOLUME, 2f);
				}
				else if (source.isPlaying)
				{
					source.DOFade(0f, 2f).OnComplete(() =>
					{
						source.Stop();
					});
				}
			}
		}
		

		//private void SetMusicState(bool machineMode)
		//{
		//	if (machineMode)
		//	{
		//		_musicPlayer.DOFade(0, 3);
		//		_musicMachine.DOFade(MAX_VOLUME, 3);
		//		_musicMachine.Play();
		//	}
		//	else
		//	{
		//		_musicMachine.DOFade(0, 3);
		//		_musicPlayer.DOFade(MAX_VOLUME, 3);
		//	}
		//}
		internal void SetMachineDriveEffect(bool startDriving)
		{
			if (startDriving)
				_machineOn.Play();
			else
				_turnOff.Play();
			
		}

		internal void SetPlayerHealthAudio(float value)
		{
			_playerHeal.Play();
		}

		internal void PlayRadio()
		{
			_radio.Play();
		}

		internal void ItemRecolectable()
		{
			_itemRecolectable.Play();
		}

		internal void SetPlayerDamageAudio(float value)
		{
			_playerHurt.Play();
		}

		internal void PlayShakeBox()
		{
			_shakeBox.Play();
		}

		internal void PlayUnlockSound()
		{
			_openLock.Play();
		}

		internal void SetDoorWarehouseSound()
		{
			_openDoorWarehouse.Play();
		}

		internal void CutDownTreeSound()
		{
			_cutDownTree.Play();
		}

		internal void PlayInterference()
		{
			_interferenceRadio.Play();
		}

		internal void UnderWater()
		{
			_underWater.Play();
		}

		internal void StopUnderWater()
		{
			_underWater.Stop();
		}

		internal void SetMusicGameOver()
		{
			_musicGameOver.Play();
		}

		internal void PlayRain()
		{
			_rain.Play();
		}

		internal void StopRain()
		{
			_rain.Stop();
		}

		internal void PlayGearRotationSound()
		{
			_puzzleGears.Play();
		}

		internal void PlayCorrectSound()
		{
			_correctGear.Play();
		}

		internal void PlaySiren()
		{
			_siren.Play();
		}

		internal void LaserSound()
		{
			_laser.Play();
		}

		internal void StopLaserSound()
		{
			_laser.Stop();
		}
		#endregion

	}
}