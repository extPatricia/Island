using UnityEngine;
using System;

namespace Deforestation.Machine.Weapon
{
	[RequireComponent(typeof(Rigidbody))]
	public class Bullet : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] GameObject _explosionPrefab;
		[SerializeField] float _force  = 50f;
		[SerializeField] float _damage  = 20f;
		private Rigidbody _rigidbody;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			_rigidbody = GetComponent<Rigidbody>();
		}

		private void Start()
		{
			_rigidbody.velocity = transform.forward * _force;
		}
	
		private void OnTriggerEnter(Collider other)
		{
			HealthSystem healthSystem = other.GetComponent<HealthSystem>();

			if (healthSystem != null)
			{
				healthSystem.TakeDamage(_damage);
			}
			Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
			Destroy(gameObject, 1);
			GetComponent<Collider>().enabled = false;
		}
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		#endregion

	}
}