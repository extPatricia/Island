using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using DG.Tweening;
using Deforestation;
using UnityEngine.Assertions.Must;
using StarterAssets;

public class InventoryController : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[SerializeField] private GameObject _panelInventory;
	private bool _isActive = false;
	#endregion

	#region Unity 
	private void Start()
	{
		_panelInventory.SetActive(false);
	}

	private void Update()
	{
		if (FinalCinematicVideo.IsVideoPlaying)
			return;

		if (Input.GetKeyUp(KeyCode.I))
		{
			if (_isActive)
				CloseInventory();
			else
				OpenInventory();
		}

	}
	#endregion

	#region Public Methods
	public void CloseInventory()
	{
		_isActive = false;

		Time.timeScale = 1f;

		_panelInventory.SetActive(false);

		GameController.Instance.PlayerController.enabled = true;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		
	}

	public void OpenInventory()
	{
		GameController.Instance.UIGameController.CloseAllPanels();

		_isActive = true;
		_panelInventory.SetActive(true);

		Time.timeScale = 0f;

		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;

		GameController.Instance.PlayerController.enabled = false;
	}
	#endregion

	#region Private Methods
	#endregion

}
