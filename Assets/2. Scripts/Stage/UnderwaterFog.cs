using UnityEngine;
using System;

namespace Deforestation.Stage
{
	public class UnderwaterFog : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private Color _waterColor = new Color(87, 173, 217);
		[SerializeField] private Color _otherWaterColor = new Color(106, 181, 205);
		[SerializeField] private BoxCollider _waterVolumne;
		[SerializeField] private BoxCollider _waterVolumneOther;
		private bool _isUnderwater;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{
			UpdateUnderwaterState();
		}
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		private void UpdateUnderwaterState()
		{
			bool insideWaterVolume = _waterVolumne != null && _waterVolumne.bounds.Contains(transform.position);

			bool insideWaterOther = _waterVolumneOther != null && _waterVolumneOther.bounds.Contains(transform.position);

			bool isInsideWater = insideWaterVolume || insideWaterOther;

			if (isInsideWater && !_isUnderwater)
			{
				_isUnderwater = true;
				RenderSettings.fog = true;
				RenderSettings.fogColor = insideWaterVolume ? _waterColor : _otherWaterColor;
				
				GameController.Instance.AudioController.UnderWater();
			}
			else if (!isInsideWater && _isUnderwater)
			{
				_isUnderwater = false;
				RenderSettings.fog = false;
				GameController.Instance.AudioController.StopUnderWater();
			}
		}
		#endregion

	}
}