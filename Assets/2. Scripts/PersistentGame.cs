using UnityEngine;
using System;

namespace Deforestation
{
	public class PersistentGame : MonoBehaviour
	{
		public static PersistentGame Instance { get; private set; }

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Destroy(gameObject);
				return;
			}

			Instance = this;
			DontDestroyOnLoad(gameObject);
		}

		public void EndGame()
		{
			Destroy(gameObject);
		}

		private void OnDestroy()
		{
			if (Instance == this)
				Instance = null;
		}
	}
}