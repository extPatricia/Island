using UnityEngine;
using System;

namespace Deforestation.UI
{
	public class LockPanel : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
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
		#endregion

		#region Private Methods
		#endregion

	}
}