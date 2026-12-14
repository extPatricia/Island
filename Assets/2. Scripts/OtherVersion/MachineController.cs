//using Deforestation.Dialogue;
//using Deforestation.Machine.Weapon;
//using Deforestation.UI;
//using System;
//using System.Collections;
//using UnityEngine;

//namespace Deforestation.Machine
//{
//	[RequireComponent(typeof(HealthSystem))]
//	public class MachineController : MonoBehaviour
//	{    
//		#region Properties
//		public HealthSystem HealthSystem => _healthSystem;
//		public WeaponController WeaponController;

//		// Sonido de activar/desactivar maquina
//		public Action<bool> OnMachineDriveChange;
//		#endregion

//		#region Fields
//		[Header("Dialogue")]
//		[SerializeField] private DialogueData _firstDialogue;
//		[SerializeField] private DialogueData _noEnergyDialogue;

//		private bool _firstActivationCompleted = false;
//		private bool _isPlayingFirstActivation = false;

//		private HealthSystem _healthSystem;
//		private MachineMovement _machineMovement;
//		private Animator _anim;

//		private Coroutine _firstActivationCoroutine;
//		#endregion

//		#region Unity Callbacks
//		void Awake()
//		{
//			_healthSystem = GetComponent<HealthSystem>();
//			_machineMovement = GetComponent<MachineMovement>();
//			_anim = GetComponent<Animator>();
//		}

//		private void Start()
//		{
//			//_machineMovement.enabled = false;
//		}

//		// Update is called once per frame
//		void Update()
//		{
//			if (!GameController.Instance.MachineModeOn)
//				return;

//			if (GameController.Instance.UIGameController.IsNotePanelOpen)
//				return;

//			if (Input.GetKeyDown(KeyCode.Escape))
//			{
//				if (_isPlayingFirstActivation)
//					return;

//				StopDriving();
//			}
//		}

//		#endregion

//		#region Public Methods
//		public void StartDriving(bool machineMode)
//		{
//			if (!machineMode)
//				return;

//			if (!_firstActivationCompleted)
//			{
//				if (!_isPlayingFirstActivation)
//						StartCoroutine(FirstActivation());

//					return;
//			}

//			EnableMachineMovement();
//		}

//		public void StopDriving()
//		{
//			//GameController.Instance.MachineMode(false);
//			//StopMoving();
//			//OnMachineDriveChange?.Invoke(false);

//			_machineMovement.enabled = false;
//			_anim.SetBool("Move", false);

//			GameController.Instance.MachineMode(false);

//			OnMachineDriveChange?.Invoke(false);
//		}

//		public void StopMoving()
//		{
//			//_machineMovement.enabled = false;
//			//_anim.SetBool("Move", false);

//			//GameController.Instance.DialogueManager.StartDialogue(_noEnergyDialogue);
//			if (!_machineMovement.enabled)
//				return;

//			_machineMovement.enabled = false;
//			_anim.SetBool("Move", false);

//			GameController.Instance.DialogueManager.StartDialogue(_noEnergyDialogue);
//			GameController.Instance.UIGameController.ShowMessagePuzzle("No power. Press ESC to exit the robot.");

//		}
//		#endregion

//		#region Private Methods
//		private IEnumerator FirstActivation()
//		{
//			_isPlayingFirstActivation = true;

//			// Despertar la máquina
//			_anim.SetTrigger("WakeUp");

//			// Dialogue
//			yield return StartCoroutine(PlayDialogue(_firstDialogue));

//			GameController.Instance.UIGameController.ShowMachineHealthPanel();

//			_firstActivationCompleted = true;
//			_isPlayingFirstActivation = false;

//			EnableMachineMovement();
//		}

//		private IEnumerator PlayDialogue(DialogueData dialogueData)
//		{
//			if (dialogueData == null)
//				yield break;

//			bool dialogueFinished = false;

//			Action onDialogueEnded = () =>
//			{
//				dialogueFinished = true;
//			};

//			GameController.Instance.DialogueManager.OnDialogueEnded += onDialogueEnded;
//			GameController.Instance.DialogueManager.StartDialogue(dialogueData);

//			yield return null;

//			if (!dialogueFinished)
//			{
//				while (!dialogueFinished)
//					yield return null;
//			}

//			GameController.Instance.DialogueManager.OnDialogueEnded -= onDialogueEnded;
//		}

//		private void EnableMachineMovement()
//		{
//			enabled = true;
//			_machineMovement.enabled = true;
//			// Despertar la máquina
//			_anim.SetTrigger("WakeUp");
//			_anim.SetBool("Move", true);
//			OnMachineDriveChange?.Invoke(true);
//		}
//		#endregion

//	}
//}