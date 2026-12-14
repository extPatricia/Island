using UnityEngine;
using System;
using Deforestation.Machine;
using Deforestation.UI;
using Deforestation.Recolectables;
using Deforestation.Interacts;
using Cinemachine;
using StarterAssets;
using Deforestation.Audio;
using Deforestation.Menu;
using Deforestation.Dialogue;
using Deforestation.Player;
using Deforestation.Notes;
using Deforestation.Stage;
using UnityEngine.SceneManagement;


namespace Deforestation
{
	public class GameController : Singleton<GameController>
	{
		#region Properties
		public UIGameController UIGameController => _uiGameController; 
	//	public MachineController MachineController => _machineController;
		public CharacterController CharacterController => _characterController;
		public HealthSystem PlayerHealth => _playerHealth;
		public Inventory Inventory => _inventory;
		public InteractionSystem InteractionSystem => _interactionSystem;
		public TreeTerrainController TreeTerrainController => _treeTerrainController;
		public Camera MainCamera;
		public FirstPersonController PlayerController => _playerController;
		public DialogueManager DialogueManager => _dialogueManager;
		public AudioController AudioController => _audioController;
		public PlayerHealSystem PlayerHealSystem => _playerHealSystem;
		public NoteManager NoteManager => _noteManager;
		public FlashlightController FlashlightController => _flashlightController;
		public LightingController LightingController => _lightingController;
		public WarehouseTransitionManager WarehouseTransitionManager => _warehouseTransitionManager;
		public TreeInteraction CurrentTree { get; set; }

		public Action<bool> OnMachineModeChanged;

		public bool MachineModeOn
		{
			get
			{
				return _machineModeOn;
			}
			private set
			{			
				_machineModeOn = value;
				OnMachineModeChanged?.Invoke(_machineModeOn);
			}
		}
		#endregion

		#region Fields
		[Header("Player")]
		[SerializeField] private CharacterController _characterController;
		[SerializeField] private HealthSystem _playerHealth;
		[SerializeField] private Inventory _inventory;
		[SerializeField] private InteractionSystem _interactionSystem;
		[SerializeField] private FirstPersonController _playerController;

		[Header("Cameras")]
		[SerializeField] private CinemachineVirtualCamera _virtualCamera;
		[SerializeField] private Transform _playerFollow;
		[SerializeField] private float _gameCameraHeight = 2.3f;
		[SerializeField] private float _warehouseCameraHeight = 2f;

		//[Header("Machine")]
		//[SerializeField] private MachineController _machineController;
		//[SerializeField] private Transform _machineExitPoint;

		[Header("UI")]
		[SerializeField] private UIGameController _uiGameController;
		
		[Header("Terrain")]
		[SerializeField] private TreeTerrainController _treeTerrainController;

		[Header("Game Over")]
		[SerializeField] private GameOverController _gameOverController;

		[Header("Audio")]
		[SerializeField] private AudioController _audioController;

		[Header("Dialogue")]
		[SerializeField] private DialogueManager _dialogueManager;

		[Header("Player Heal")]
		[SerializeField] private PlayerHealSystem _playerHealSystem;

		[Header("Notes")]
		[SerializeField] private NoteManager _noteManager;

		[Header("Audio")]
		[SerializeField] private DialogueData _resources;

		[Header("Flashlight")]
		[SerializeField] private FlashlightController _flashlightController;

		[Header("Lighting")]
		[SerializeField] private LightingController _lightingController;

		[Header("Warehouse Transition")]
		[SerializeField] private WarehouseTransitionManager _warehouseTransitionManager;

		//Events
		private bool _machineModeOn;
		private Transform _originalPlayerParent;
		#endregion

		#region Unity Callbacks
		protected override void Awake()
		{
			_originalPlayerParent = _characterController.transform.parent;
		}
		// Start is called before the first frame update
		void Start()
		{
			//UI Update
			_playerHealth.OnHealthChanged += _uiGameController.UpdateUIPlayerHealth;
			_playerHealth.OnDamageTaken += _audioController.SetPlayerDamageAudio;
			_playerHealth.OnHealthChanged += _audioController.SetPlayerHealthAudio;

			//_machineController.HealthSystem.OnHealthChanged += _uiGameController.UpdateUIMachineHealth;
			//_machineController.OnMachineDriveChange += _audioController.SetMachineDriveEffect;
			//MachineMode(false);
			

			_playerHealth.OnDeath += () =>
			{
				_gameOverController.ShowGameOver("OPERATOR DECEASED");
			};


		}

		#endregion

		#region Public Methods
		public void TeleportPlayer(Vector3 position)
		{
			_characterController.enabled = false;
			_characterController.transform.position = position;
			_characterController.enabled = true;
		}

		//public void MachineMode(bool machineMode)
		//{
		//	bool wasInMachineMode = MachineModeOn;
		//	MachineModeOn = machineMode;

		//	if (machineMode && !Inventory.HasResource(RecolectableType.CrystalBlue))
		//	{
		//		_dialogueManager.StartDialogue(_resources);
		//		return;
		//	}

		//	MachineModeOn = machineMode;
		//	// Player
		//	_characterController.gameObject.SetActive(!machineMode);
		//	_characterController.enabled = !machineMode;	

		//	// Cursor + UI
		//	if (machineMode)
		//	{
			
		//		if (Inventory.HasResource(RecolectableType.CrystalBlue))
		//		{
		//			_machineController.StartDriving(machineMode);
		//		}

		//		_characterController.transform.parent = _machineController.transform;
		//		_uiGameController.HideInteraction();
		//		Cursor.lockState = CursorLockMode.None;

		//		_virtualCamera.Follow = _machineFollow;

		//		_machineController.enabled = true;
		//		_machineController.WeaponController.enabled = true;
		//		//_machineController.GetComponent<MachineMovement>().enabled = true;

		//	}
		//	else
		//	{
		//		_characterController.transform.SetParent(_originalPlayerParent, true);

		//		if (wasInMachineMode)
		//		{
		//			_characterController.enabled = false;
		//			_characterController.transform.position = _machineExitPoint.position;
		//			_characterController.transform.rotation = _machineExitPoint.rotation;
		//			_characterController.enabled = true;
		//		}

		//		_virtualCamera.Follow = _playerFollow;
		//		Cursor.lockState = CursorLockMode.Locked;
				
		//		_machineController.enabled = false;
		//		_machineController.WeaponController.enabled = false;
		//		_machineController.GetComponent<MachineMovement>().enabled = false;
		//	}

		//	Cursor.visible = machineMode;
		
		//}

		internal void SetCurrentTree(TreeInteraction tree)
		{
			if (CurrentTree != null)
				CurrentTree.HealthSystem.OnHealthChanged -= _uiGameController.UpdateUITreeHealth;

			CurrentTree = tree;

			if (CurrentTree != null)
				CurrentTree.HealthSystem.OnHealthChanged += _uiGameController.UpdateUITreeHealth;
		}

		#endregion

		#region Private Methods
		private void OnEnable()
		{
			SceneManager.sceneLoaded += OnSceneLoaded;
		}

		private void OnDisable()
		{
			SceneManager.sceneLoaded -= OnSceneLoaded;
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			if (scene.name == "Game")
			{
				_playerFollow.localPosition = new Vector3(_playerFollow.localPosition.x, _gameCameraHeight, _playerFollow.localPosition.z);
			}
			else if (scene.name == "Warehouse")
			{
				_playerFollow.localPosition = new Vector3(_playerFollow.localPosition.x, _warehouseCameraHeight, _playerFollow.localPosition.z);
			}
		}
		#endregion

	}
}
