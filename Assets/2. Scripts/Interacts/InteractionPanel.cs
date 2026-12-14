using UnityEngine;
using System;
using TMPro;

namespace Deforestation.UI
{
	public class InteractionPanel : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private TextMeshProUGUI _interactionText;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			gameObject.SetActive(false);
		}

		// Update is called once per frame
		void Update()
		{

		}
		#endregion

		#region Public Methods
		public void Show(string message)
		{
			_interactionText.text = message;
			gameObject.SetActive(true);
		}

		internal void Hide()
		{
			gameObject.SetActive(false);
		}
		#endregion

		#region Private Methods
		#endregion

	}

}
