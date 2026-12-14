using UnityEngine;
using System;
using Deforestation;
using UnityEngine.UI;
using TMPro;
using Deforestation.Dialogue;

namespace Deforestation.Gun
{
	public class GunUpgradeController : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private GameObject _upgradePanel;
		[SerializeField] private GunUpgradeSystem _gunUpgradeSystem;

		[Header("Combat Module")]
		[SerializeField] private Button _combatButton;
		[SerializeField] private TextMeshProUGUI _combatText;
		[SerializeField] private DialogueData _combatUpgrade;

		[Header("Drill Module")]
		[SerializeField] private Button _drillButton;
		[SerializeField] private TextMeshProUGUI _drillText;
		[SerializeField] private DialogueData _drillUpgrade;

		//[Header("Energy Module")]
		//[SerializeField] private Button _energyButton;
		//[SerializeField] private TextMeshProUGUI _energyText;
		//[SerializeField] private DialogueData _energyUpgrade;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			_upgradePanel.SetActive(false);

			UpdateUpgradeButton(GunUpgradeType.CombatModule, _combatButton, _combatText);
			UpdateUpgradeButton(GunUpgradeType.DrillModule, _drillButton, _drillText);
			//UpdateUpgradeButton(GunUpgradeType.EnergyModule, _energyButton, _energyText);
		}

		// Update is called once per frame
		void Update()
		{
			if (FinalCinematicVideo.IsVideoPlaying)
				return;

			if (GameController.Instance.DialogueManager.IsDialogueActive)
				return;

			if (Input.GetKeyUp(KeyCode.U))
			{
				if (_upgradePanel.activeSelf)
					CloseUpgradePanel();
				else
					OpenUpgradePanel();
			}
		}

		#endregion

		#region Public Methods
		public void OpenUpgradePanel()
		{
			GameController.Instance.UIGameController.CloseAllPanels();

			_upgradePanel.SetActive(true);

			Time.timeScale = 0f;

			GameController.Instance.PlayerController.enabled = false;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}

		public void CloseUpgradePanel()
		{
			_upgradePanel.SetActive(false);
			Time.timeScale = 1f;

			GameController.Instance.PlayerController.enabled = true;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			
		}

		public void BuyCombatUpgrade()
		{
			Debug.Log("BuyCombatUpgrade called");
			TryBuyUpgrade(GunUpgradeType.CombatModule, _combatButton, _combatText);
		}

		public void BuyDrillUpgrade()
		{
			Debug.Log("BuyDrillUpgrade called");
			TryBuyUpgrade(GunUpgradeType.DrillModule, _drillButton, _drillText);
		}

		public void BuyEnergyUpgrade()
		{
			Debug.Log("BuyEnergyUpgrade called");
			
			//TryBuyUpgrade(GunUpgradeType.EnergyModule, _energyButton, _energyText);
		}

		public void TryBuyUpgrade(GunUpgradeType upgrade, Button button, TextMeshProUGUI buttonText)
		{
			if (_gunUpgradeSystem == null)
			{
				return;
			}

			if (_gunUpgradeSystem.TryBuyUpgrade(upgrade))
			{
				UpdateUpgradeButton(upgrade, button, buttonText);
				PlayUpgradeDialogue(upgrade);
			}
			else
			{
				//PlayInsufficientUpgradeDialogue(upgrade);
				Debug.Log("Not enough resources to buy upgrade: " + upgrade.ToString());
			}
		}
		#endregion

		#region Private Methods
		private void UpdateUpgradeButton(GunUpgradeType upgrade, Button button, TextMeshProUGUI buttonText)
		{
			if (button == null || buttonText == null)
				return;

			bool isUnlocked = _gunUpgradeSystem.IsUnlocked(upgrade);

			button.interactable = !isUnlocked;
			buttonText.text = isUnlocked ? "PURCHASED" : "PURCHASE";
		}

		private void PlayUpgradeDialogue(GunUpgradeType upgrade)
		{
			switch(upgrade)
			{
				case GunUpgradeType.CombatModule:
					GameController.Instance.DialogueManager.StartDialogue(_combatUpgrade);
					break;
				case GunUpgradeType.DrillModule:
					GameController.Instance.DialogueManager.StartDialogue(_drillUpgrade);
					break;
				//case GunUpgradeType.EnergyModule:
				//	GameController.Instance.DialogueManager.StartDialogue(_energyUpgrade);
				//	break;
			}
		}



		#endregion

	}
}