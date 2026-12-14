using UnityEngine;
using System;
using TMPro;
using Deforestation.Dialogue;

public class DialoguePanel : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[SerializeField] private TextMeshProUGUI _dialogueText;
	[SerializeField] private TextMeshProUGUI _speakerNameText;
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
	public void Show()
	{
		gameObject.SetActive(true);
	}
	public void Hide()
	{
		gameObject.SetActive(false);
	}

	public void SetText(string message)
	{
		_dialogueText.text = message;
	}

	public void SetSpeakerName(SpeakerType speaker)
	{
		_speakerNameText.text = speaker.ToString();
	}
	#endregion

	#region Private Methods
	#endregion

}
