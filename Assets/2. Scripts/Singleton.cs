using UnityEngine;

namespace Deforestation
{

	public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
	{

		private static T _instance;
		public static T Instance 
		{
			get
			{
				if (_instance == null)
				{
					_instance = FindObjectOfType<T>();
					//if (_instance == null)
					//{
					//	GameObject singletonObject = new GameObject(typeof(T).Name);
					//	_instance = singletonObject.AddComponent<T>();
					//	DontDestroyOnLoad(singletonObject);
					//}
				}
				return _instance;
			}

			private set
			{
					_instance = value;
			}
		}

		protected virtual void Awake()
		{
			if (Instance != null && Instance != this as T)
			{
				Destroy(gameObject);
				return;
			}

			Instance = this as T;
		}

		protected virtual void OnDestroy()
		{
			if (Instance == this)
			{
				Instance = null;
			}
		}
	}
}