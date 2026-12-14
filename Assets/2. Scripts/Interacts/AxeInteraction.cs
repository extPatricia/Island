using Deforestation;
using Deforestation.Dialogue;
using Deforestation.Interacts;
using Deforestation.Recolectables;
using System;
using UnityEngine;

public class AxeInteraction : MonoBehaviour, IInteractable
{
	#region Properties
	#endregion

	#region Fields
	[SerializeField] private InteractableInfo _interactableInfo;
	[SerializeField] private DialogueData _messagesDialogue;
	[SerializeField] private RecolectableType _recolectableType;
	[SerializeField] private int _count = 1;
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
	public InteractableInfo GetInfo()
	{
		return _interactableInfo;
	}

	public void Interact()
	{
		GameController.Instance.Inventory.AddRecolectable(_recolectableType, _count);

		GameController.Instance.DialogueManager.StartDialogue(_messagesDialogue); 

		GameController.Instance.AudioController.ItemRecolectable();
		Destroy(gameObject);

	}
	#endregion

	#region Private Methods
	#endregion

}
