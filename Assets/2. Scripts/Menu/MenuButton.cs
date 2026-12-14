using UnityEngine;
using System;
using UnityEngine.EventSystems;
using DG.Tweening;

namespace Deforestation.Menu
{
	public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private float _hoverScale = 1f;
		[SerializeField] private float _duration = 1f;

		private Vector3 _originalScale;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			_originalScale = transform.localScale;
		}
		#endregion

		#region Public Methods
		public void OnPointerEnter(PointerEventData eventData)
		{
			transform.DOKill(); // Kill any ongoing tweens to prevent conflicts
			transform.DOScale(_originalScale * _hoverScale, _duration).SetEase(Ease.OutBack).SetUpdate(true);
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			transform.DOKill();
			transform.DOScale(_originalScale, _duration).SetEase(Ease.OutQuad).SetUpdate(true);
		}

		public void OnDisable()
		{
			transform.DOKill();
			transform.localScale = _originalScale;
		}
		#endregion

		#region Private Methods
		#endregion

	}
}