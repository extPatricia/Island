using UnityEngine;
using System;
using TMPro;
using UnityEngine.UI;

namespace Deforestation.UI
{
	public class AntenaPanel : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private TextMeshProUGUI _message;
		[SerializeField] private Slider _sliderAntenna;
		[SerializeField] private float _showTime = 1f;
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
		public void Show(string message)
		{
			_message.text = message;
			gameObject.SetActive(true);

			CancelInvoke(nameof(Hide));
			Invoke(nameof(Hide), _showTime);
		}

		public void Hide()
		{
			gameObject.SetActive(false);
		}
		#endregion

		#region Private Methods
		#endregion

	}
}