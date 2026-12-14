using Deforestation.Dialogue;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Deforestation.Player
{
	public class PlayerHealPanel : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private Image _progressImage;
		[SerializeField] private TextMeshProUGUI _text;
		[SerializeField] private TextMeshProUGUI _resourcesText;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			SetProgress(0f);
		}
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


		public void SetProgress(float progress)
		{
			_progressImage.fillAmount = progress;
		}

		public void SetText(string text)
		{
			_text.text = text;
		}

		public void SetResourcesText(string resourcesText)
		{
			_resourcesText.text = resourcesText;
		}

		//public void ShowTemporaryMessage(string message, float duration)
		//{
		//	CancelInvoke(nameof(Hide));

		//	SetText(message);
		//	gameObject.SetActive(true);

		//	Invoke(nameof(Hide), duration);
		//}
		#endregion

		#region Private Methods
		#endregion

	}
}