using System;
using TMPro;
using UnityEngine;

public class PuzzlePanel : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[SerializeField] private TextMeshProUGUI _message;
	[SerializeField] private TextMeshProUGUI _controls;
	[SerializeField] private float _showTime = 2f;
	#endregion

	#region Unity Callbacks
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
	public void ShowMessage(string message)
	{
		_message.text = message;
		gameObject.SetActive(true);
		_controls.gameObject.SetActive(false);
		_message.gameObject.SetActive(true);

		CancelInvoke(nameof(Hide));
		Invoke(nameof(Hide), _showTime);
	}

	public void Hide()
	{
		gameObject.SetActive(false);
	}

	public void ShowControls()
	{
		gameObject.SetActive(true);
		_controls.gameObject.SetActive(true);
		_message.gameObject.SetActive(false);
	}
	#endregion

	#region Private Methods
	#endregion


}
