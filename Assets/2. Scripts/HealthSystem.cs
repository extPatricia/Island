using System;
using UnityEngine;
using UnityEngine.Events;

namespace Deforestation
{
	public class HealthSystem : MonoBehaviour
	{
		#region Properties
		public float MaxHealth => _maxHealth;
		public float CurrentHealth => _currentHealth;
		public bool IsDead => _isDead;
		#endregion

		#region Fields
		[SerializeField] private float _maxHealth = 100f;
		[SerializeField, Range(0f, 1f)] private float _damageReceivedMultiplier = 1f;
		
		private float _currentHealth;
		private bool _isDead;


		public event Action<float> OnHealthChanged;
		public event Action<float> OnDamageTaken;
		public event Action OnDeath;

		#endregion

		#region Unity Callbacks
		void Awake()
		{
			_currentHealth = _maxHealth;
			_isDead = false;
		}
		#endregion

		#region Public Methods
		public void TakeDamage(float amount)
		{
			if (_isDead || amount <= 0f)
				return;

			float damage = amount * _damageReceivedMultiplier;

			_currentHealth = Mathf.Max(0f, _currentHealth - damage);

			OnDamageTaken?.Invoke(damage);
			OnHealthChanged?.Invoke(_currentHealth);

			if (_currentHealth <= 0)
			{
				Die();
			}
		}
		public void Heal(float amount)
		{
			if (_isDead || amount <= 0f)
				return;

			_currentHealth = Mathf.Min(_currentHealth + amount, _maxHealth);
			OnHealthChanged?.Invoke(_currentHealth);
		}
		void Die()
		{
			if (_isDead)
				return;

			_isDead = true;
			OnDeath?.Invoke();
			//Destroy(gameObject);
		}

		public void SetDamageReceivedMultiplier(float multiplier)
		{
			_damageReceivedMultiplier = Mathf.Clamp01(multiplier);
		}
		#endregion

		#region Private Methods
		#endregion

	}
}