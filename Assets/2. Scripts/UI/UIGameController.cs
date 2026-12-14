using UnityEngine;
using System;
using TMPro;
using Deforestation.Recolectables;
using Deforestation.Interacts;
using UnityEngine.UI;
using UnityEngine.Audio;
using Deforestation.Dialogue;
using static Deforestation.Dialogue.DialogueData;
using Deforestation.Player;
using Deforestation.Notes;
using Deforestation.Menu;
using Deforestation.Gun;

namespace Deforestation.UI
{
	
	public class UIGameController : MonoBehaviour
	{
		#region Properties
		public bool IsNotePanelOpen => _readingPanel.IsOpen;
		#endregion

		#region Fields
		private Inventory _inventory => GameController.Instance.Inventory;
		private InteractionSystem _interactionSystem => GameController.Instance.InteractionSystem;
		private DialogueManager _dialogueManager => GameController.Instance.DialogueManager;
		private PlayerHealSystem _playerHealSystem => GameController.Instance.PlayerHealSystem;

		[Header("Controller")]
		[SerializeField] private InventoryController _inventoryController;
		[SerializeField] private PauseController _pauseController;
		[SerializeField] private NoteController _noteController;
		[SerializeField] private GunUpgradeController _gunUpgradeController;

		[Header("Settings")]
		[SerializeField] private AudioMixer _audioMixer;
		[SerializeField] private Button _settingsButton;
		[SerializeField] private Slider _fxSlider;
		[SerializeField] private Slider _musicSlider;

		[Header("Inventory")]
		[SerializeField] private TextMeshProUGUI _crystalBlueText;
		[SerializeField] private TextMeshProUGUI _crystalGreenText;
		[SerializeField] private TextMeshProUGUI _crystalPurpleText;
		[SerializeField] private TextMeshProUGUI _woodText;
		[SerializeField] private TextMeshProUGUI _rockText;
		[SerializeField] private TextMeshProUGUI _noteText;
		[SerializeField] private TextMeshProUGUI _serumText;
		[SerializeField] private TextMeshProUGUI _metalText;
		[SerializeField] private TextMeshProUGUI _keyText;
		[SerializeField] private TextMeshProUGUI _cardText;

		[Header("Interaction")]
		[SerializeField] private InteractionPanel _interactionPanel;

		[Header("Life")]
		[SerializeField] private Slider _playerSlider;
		//[SerializeField] private Slider _machineSlider;

		[Header("Tree")]
		[SerializeField] private Slider _treeSlider;

		[Header("Dialogue")]
		[SerializeField] private DialoguePanel _dialoguePanel;

		[Header("PlayerHeal")]
		[SerializeField] private PlayerHealPanel _playerHealPanel;

		[Header("Notes")]
		[SerializeField] private ReadingPanel _readingPanel;

		[Header("Lock")]
		[SerializeField] private LockPanel _lockPanel;

		[Header("Antena")]
		[SerializeField] private AntenaPanel _antenaPanel;
		[SerializeField] private Slider _antenaSlider;

		[Header("PuzzleWarehouse")]
		[SerializeField] private PuzzlePanel _puzzlePanel;

		[Header("Weapon Energy")]
		[SerializeField] private Slider _weaponEnergySlider;

		private enum RecoveryPanelOwner
		{
			Player,
			Machine,
			None
		}

		private RecoveryPanelOwner _recoveryPanelOwner = RecoveryPanelOwner.None;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			// My Events
			_inventory.OnInventoryUpdated += UpdateUIInventory;
			_interactionSystem.OnShowInteraction += ShowInteraction;
			_interactionSystem.OnHideInteraction += HideInteraction;

			// Settings Events
			_musicSlider.onValueChanged.AddListener(MusicVolumeChange);
			_fxSlider.onValueChanged.AddListener(FXVolumeChange);

			// Dialogue Events
			_dialogueManager.OnDialogueStarted += StartDialogue;
			_dialogueManager.OnDialogueEnded += EndDialogue;
			_dialogueManager.OnDialogueLineChanged += UpdateDialogueLine;

			// Player Heal Events
			_playerHealSystem.OnShowHealMessage += ShowPlayerHealPanel;
			_playerHealSystem.OnHideHealMessage += HidePlayerHealPanel;
			_playerHealSystem.OnHealProgressChanged += SetPlayerHealProgress;
			_playerHealSystem.OnHealResourcesChanged += UpdatePlayerHealResources;
			_playerHealSystem.OnHealingStateChanged += SetPlayerHealingState;

			// Antena
			_antenaSlider.gameObject.SetActive(false);

			// Weappon
			_weaponEnergySlider.gameObject.SetActive(false);
			_inventory.OnInventoryUpdated += UpdateWeaponEnergySlider;
		}

		// Update is called once per frame
		void Update()
		{

		}
		#endregion

		#region Public Methods
		public void ShowInteraction(string message)
		{
			_interactionPanel.Show(message);

			if (GameController.Instance.CurrentTree != null)
				_treeSlider.gameObject.SetActive(true);
		}

		public void HideInteraction()
		{
			_interactionPanel.Hide();
			_treeSlider.gameObject.SetActive(false);
		}

		public void UpdateUITreeHealth(float value)
		{
			_treeSlider.value = value;
		}

		public void StartDialogue()
		{
			_dialoguePanel.Show();
		}

		public void EndDialogue()
		{
			_dialoguePanel.Hide();
		}
		public void UpdateDialogueLine(DialogueLine line)
		{
			_dialoguePanel.SetText(line.lineText);
		}

		public void ShowNote(string title, string text, DialogueData dialogue = null)
		{
			_readingPanel.Show(title, text, dialogue);
		}

		public void ShowLockControls()
		{
			_lockPanel.Show();
		}

		public void HideLockControls()
		{
			_lockPanel.Hide();
		}

		public void ShowFeedbackAntena(string messagee)
		{
			_antenaPanel.Show(messagee);
		}

		public void ShowAntenaProgress(float progress)
		{
			_antenaSlider.gameObject.SetActive(true);
			_antenaSlider.value = progress;
		}

		public void HideAntenaProgress()
		{
			_antenaSlider.gameObject.SetActive(false);
			_antenaSlider.value = 0;
		}

		public void ShowPuzzleControls()
		{
			_puzzlePanel.ShowControls();
		}

		public void HidePuzzleControls()
		{
			_puzzlePanel.Hide();
		}

		public void ShowMessagePuzzle(string message)
		{
			_puzzlePanel.ShowMessage(message);
		}

		//To close all UI panels
		public void CloseAllPanels()
		{
			_inventoryController.CloseInventory();
			_pauseController.ResumeGame();
			_noteController.CloseNotes();
			_gunUpgradeController.CloseUpgradePanel();

			_readingPanel.Hide();
		}


		public void ShowPlayerHealPanel()
		{
			if (_recoveryPanelOwner == RecoveryPanelOwner.Machine)
				return;

			_recoveryPanelOwner = RecoveryPanelOwner.Player;

			_playerHealPanel.SetText("OPERATOR VITALS DAMAGED\nHold H to restore health");
			_playerHealPanel.SetProgress(0f);
			_playerHealPanel.Show();
		}

		public void SetPlayerHealProgress(float progress)
		{
			if (_recoveryPanelOwner == RecoveryPanelOwner.Player)
				_playerHealPanel.SetProgress(progress);
		}

		public void HidePlayerHealPanel()
		{
			if (_recoveryPanelOwner != RecoveryPanelOwner.Player)
				return;

			_recoveryPanelOwner = RecoveryPanelOwner.None;
			_playerHealPanel.SetProgress(0f);
			_playerHealPanel.Hide();
		}

		public void UpdatePlayerHealResources(int blue, int requiredCrystalBlue, int green, int requiredCrystalGreen)
		{
			string blueColor = blue >= requiredCrystalBlue
				? "#B9D6A5" : "#E69B91";

			string greenColor = green >= requiredCrystalGreen
				? "#B9D6A5" : "#E69B91";

			string message =
				$"Crystal Blue: <color={blueColor}>{blue}/{requiredCrystalBlue}</color>\n" +
				$"Crystal Green: <color={greenColor}>{green}/{requiredCrystalGreen}</color>";

			if (blue < requiredCrystalBlue || green < requiredCrystalGreen)
				message += "\n<color=#E69B91>INSUFFICIENT RESOURCES</color>";

			_playerHealPanel.SetResourcesText(message);
		}

		public void SetPlayerHealingState(bool isHealing)
		{
			if (_recoveryPanelOwner != RecoveryPanelOwner.Player)
				return;

			_playerHealPanel.SetText(
				isHealing
					? "RESTORING OPERATOR VITALS..."
					: "OPERATOR VITALS DAMAGED\nHold H to restore health"
			);
		}

		//public void ShowMachineHealthPanel()
		//{
		//	_machineSlider.gameObject.SetActive(true);
		//}

		public void ShowMachineRepairPanel()
		{
			if (_recoveryPanelOwner == RecoveryPanelOwner.Player)
				return;

			_recoveryPanelOwner = RecoveryPanelOwner.Machine;

			_playerHealPanel.SetText("REPAIRING HX-07...");
			_playerHealPanel.Show();
		}

		public void SetMachineRepairProgress(float progress)
		{
			if (_recoveryPanelOwner == RecoveryPanelOwner.Machine)
				_playerHealPanel.SetProgress(progress);
		}

		public void HideMachineRepairPanel()
		{
			if (_recoveryPanelOwner != RecoveryPanelOwner.Machine)
				return;

			_recoveryPanelOwner = RecoveryPanelOwner.None;
			_playerHealPanel.SetProgress(0f);
			_playerHealPanel.Hide();
		}

		public void ShowWeaponEnergy(int current, int max)
		{
			_weaponEnergySlider.gameObject.SetActive(true);

			_weaponEnergySlider.maxValue = Mathf.Max(1, max);
			_weaponEnergySlider.value = current;
		}

		public void UpdateWeaponEnergy(int current)
		{
			if (_weaponEnergySlider.gameObject.activeSelf)
				_weaponEnergySlider.value = current;
		}

		public void HideWeaponEnergy()
		{
			_weaponEnergySlider.gameObject.SetActive(false);
		}

		#endregion

		#region Private Methods

		private void MusicVolumeChange(float value)
		{
			_audioMixer.SetFloat("MusicVolume", Mathf.Lerp(-60f, 0f, value));
		}

		private void FXVolumeChange(float value)
		{
			_audioMixer.SetFloat("FXVolume", Mathf.Lerp(-60f, 0f, value));
		}

		private void UpdateUIInventory()
		{
			if (_inventory.InventoryStack.ContainsKey(RecolectableType.CrystalBlue))
			{
				_crystalBlueText.text = _inventory.InventoryStack[RecolectableType.CrystalBlue].ToString();
			}
			else
			{
				_crystalBlueText.text = "0";
			}

			if (_inventory.InventoryStack.ContainsKey(RecolectableType.CrystalGreen))
			{
				_crystalGreenText.text = _inventory.InventoryStack[RecolectableType.CrystalGreen].ToString();
			}
			else
			{
				_crystalGreenText.text = "0";
			}

			if (_inventory.InventoryStack.ContainsKey(RecolectableType.CrystalPurple))
			{
				_crystalPurpleText.text = _inventory.InventoryStack[RecolectableType.CrystalPurple].ToString();
			}
			else
			{
				_crystalPurpleText.text = "0";
			}

			if (_inventory.InventoryStack.ContainsKey(RecolectableType.Wood))
			{
				_woodText.text = _inventory.InventoryStack[RecolectableType.Wood].ToString();
			}
			else
			{
				_woodText.text = "0";
			}

			if (_inventory.InventoryStack.ContainsKey(RecolectableType.Rock))
			{
				_rockText.text = _inventory.InventoryStack[RecolectableType.Rock].ToString();
			}
			else
			{
				_rockText.text = "0";
			}

			if (_inventory.InventoryStack.ContainsKey(RecolectableType.Note))
			{
				_noteText.text = _inventory.InventoryStack[RecolectableType.Note].ToString();
			}
			else
			{
				_noteText.text = "0";
			}

			if (_inventory.InventoryStack.ContainsKey(RecolectableType.Serum))
			{
				_serumText.text = _inventory.InventoryStack[RecolectableType.Serum].ToString();
			}
			else
			{
				_serumText.text = "0";
			}

			if (_inventory.InventoryStack.ContainsKey(RecolectableType.Metal))
			{
				_metalText.text = _inventory.InventoryStack[RecolectableType.Metal].ToString();
			}
			else
			{
				_metalText.text = "0";
			}

			if (_inventory.InventoryStack.ContainsKey(RecolectableType.Key1))
			{
				_keyText.text = _inventory.InventoryStack[RecolectableType.Key1].ToString();
			}
			else
			{
				_keyText.text = "0";
			}

			if (_inventory.InventoryStack.ContainsKey(RecolectableType.Key2))
			{
				int key1 = Convert.ToInt32(_keyText.text);
				int key2 = _inventory.InventoryStack[RecolectableType.Key2];
				int totalKeys = key1 + key2;

				_keyText.text = totalKeys.ToString();
			}
			else
			{
				_keyText.text = _keyText.text;
			}

			if (_inventory.InventoryStack.ContainsKey(RecolectableType.KeyCard))
			{
				_cardText.text = _inventory.InventoryStack[RecolectableType.KeyCard].ToString();
			}
			else
			{
				_cardText.text = _cardText.text;
			}

		}

		internal void UpdateUIPlayerHealth(float value)
		{
			_playerSlider.value = value;
		}

		//internal void UpdateUIMachineHealth(float value)
		//{
		//	_machineSlider.value = value;	
		//}

		private void UpdateWeaponEnergySlider()
		{
			int currentEnergy = 0;

			if (_inventory.InventoryStack.TryGetValue(RecolectableType.CrystalBlue, out int amount))
			{
				currentEnergy = amount;
			}

			_weaponEnergySlider.value = currentEnergy;
		}

		#endregion

	}
}