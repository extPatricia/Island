using StarterAssets;
using System;
using UnityEngine;

namespace Deforestation.Player
{

	public class PlayerAnimationController : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private Animator _animator;
		[SerializeField] private CharacterController _characterController;
		[SerializeField] private FirstPersonController _playerController;
		[SerializeField] private HealthSystem _healthSystem;

		private bool _wasGrounded;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{
			if (_animator == null || _characterController == null)
				return;

			bool grounded = _characterController.isGrounded;
			Vector3 velocity = _characterController.velocity;
			velocity.y = 0f;

			bool moving = velocity.magnitude > 0.1f;

			float speed = 0f;

			if (moving)
			{
				bool sprinting = _playerController != null && _playerController.enabled && Input.GetKey(KeyCode.LeftShift);

				speed = sprinting ? 1f : 0.5f;
			}

			_animator.SetFloat("Speed", speed);
			_animator.SetBool("Grounded", grounded);

			if (_wasGrounded && !grounded && _characterController.velocity.y > 0.1f)
			{
				_animator.SetTrigger("Jump");
			}

			_wasGrounded = grounded;
		}
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		private void OnEnable()
		{
			if (_healthSystem != null)
				_healthSystem.OnDeath += HandleDeath;
		}

		private void OnDisable()
		{
			if (_healthSystem != null)
				_healthSystem.OnDeath -= HandleDeath;
		}

		private void HandleDeath()
		{
			if (_animator != null)
				_animator.SetTrigger("Death");

			enabled = false;
		}
		#endregion

	}
}