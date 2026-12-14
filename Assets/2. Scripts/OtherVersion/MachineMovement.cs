using UnityEngine;
using System;
using Deforestation.Recolectables;
using Deforestation.Dinosaurs;
using Deforestation.Dialogue;

namespace Deforestation.Machine
{
	[RequireComponent(typeof(Rigidbody))]
	public class MachineMovement : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private float _speed = 500f;
		[SerializeField] private float _speedRotation = 15f;

		private Rigidbody _rb;
		private Vector3 _movementDirection;
		private float _verticalInput;
		private float _horizontalInput;
		private Inventory _inventory => GameController.Instance.Inventory;

		[Header("Energy")]
		[SerializeField] private float _energyDecayRate = 20f;
		private float _energyTimer = 0f;
		#endregion

		#region Unity Callbacks

		private void Awake()
		{
			_rb = GetComponent<Rigidbody>();
		}

		// Update is called once per frame
		void Update()
		{
			if (_inventory.HasResource(RecolectableType.CrystalBlue))
			{
				_verticalInput = Input.GetAxis("Vertical");
				_horizontalInput = Input.GetAxis("Horizontal");

				if (_horizontalInput != 0 || _verticalInput != 0)
				{
					_energyTimer += Time.deltaTime;

					if (_energyTimer >= _energyDecayRate)
					{
						_energyTimer = 0f;
						_inventory.UseResource(RecolectableType.CrystalBlue);
					}
				}
				else
				{
					_energyTimer = 0f;
				}
			}
			else
			{
				_verticalInput = 0f;
				_horizontalInput = 0f;

				//GameController.Instance.MachineController.StopMoving();
			}
		}

		private void FixedUpdate()
		{

			//float speedMultiplier = _upgradeSystem.HasImprovedEngine? _upgradeSystem.EngineMultiplier: 1f;

			//// Dirección horizontal de avance
			//Vector3 movement = transform.right * _verticalInput;

			//// Eliminar cualquier componente vertical
			//movement.y = 0f;
			//movement.Normalize();

			//Vector3 velocity = _rb.velocity;

			//velocity.x = movement.x * _speed * speedMultiplier;
			//velocity.z = movement.z * _speed * speedMultiplier;

			//_rb.velocity = velocity;

			//// Rotación
			//if (Mathf.Abs(_horizontalInput) > 0.01f)
			//{
			//	float rotation = _horizontalInput * _speedRotation * Time.fixedDeltaTime;

			//	_rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, rotation, 0f));
			//}
		}

		private void OnCollisionEnter(Collision collision)
		{
			// Hacemos daño por contacto a un tipo de dinosaurio
			Stegasaurus dinosaur = collision.gameObject.GetComponent<Stegasaurus>();

			if (dinosaur != null)
			{
				dinosaur.HealthSystem.TakeDamage(10f);
			}

		}

		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		#endregion

	}
}