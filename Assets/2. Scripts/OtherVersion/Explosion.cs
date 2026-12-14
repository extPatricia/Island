//using Deforestation;
//using System;
//using System.Collections.Generic;
//using Unity.VisualScripting;
//using UnityEngine;
//using Random = UnityEngine.Random;

//namespace Deforestation.Machine.Weapon
//{

//	public class Explosion : MonoBehaviour
//	{
//		#region Properties
//		#endregion

//		#region Fields
//		[SerializeField] private float _explosionForce = 1000f;
//		[SerializeField] private float _explosionRadius = 15f;
//		[SerializeField] private float _maxDamage = 100f;
//		private TreeTerrainController _terrainController => GameController.Instance.TreeTerrainController;
//		#endregion

//		#region Unity Callbacks
//		// Start is called before the first frame update
//		void Start()
//		{
//			Explode();
//			Destroy(gameObject, 2f); // Destruir el objeto de la explosión después de 2 segundos
//		}

//		// Update is called once per frame
//		void Update()
//		{

//		}
//		#endregion

//		#region Public Methods
//		#endregion

//		#region Private Methods
//		private void Explode()
//		{
//			// Deteccion y reemplazo de arboles dentro del radio de explosion
//			_terrainController.DestroyTreesInRadius(transform.position, _explosionRadius);

//			// Deteccion de rocas y otros objetos que tengan colliders dentro del radio de explosion
//			Collider[] colliders = Physics.OverlapSphere(transform.position, _explosionRadius);

//			foreach (Collider hit in colliders)
//			{
//				Rigidbody rb = hit.GetComponent<Rigidbody>();
//				if (rb != null)
//				{
//					rb.AddExplosionForce(_explosionForce, transform.position, _explosionRadius);
//					rb.AddTorque(Random.insideUnitSphere * _explosionForce / 100); // Agregar torque aleatorio para rotación
//				}

//				HealthSystem health = hit.GetComponentInParent<HealthSystem>();
//				if (health != null)
//				{
//					Rock rock = hit.GetComponent<Rock>();

//					// big rocks require reinforced drill to be damaged
//					if (rock != null && rock.RequireReinforcedDrill)
//					{
//						GunUpgradeSystem upgradeSystem = GameController.Instance.MachineController.GetComponent<GunUpgradeSystem>();
						
//						if (upgradeSystem == null || !upgradeSystem.HasReinforcedDrill)
//						{
//							continue; // Skip this rock if the player doesn't have the reinforced drill
//						}
//					}

//					float distance = Vector3.Distance(transform.position, hit.transform.position);
//					float damage = Mathf.Lerp(_maxDamage, 0, distance / _explosionRadius);
//					health.TakeDamage(damage);
//				}
//			}
//		}
//		private float CalculateDamage(Vector3 targetPosition)
//		{
//			Vector3 explosionToTarget = targetPosition - transform.position;
//			float distance = explosionToTarget.magnitude;
//			float relativeDistance = (_explosionRadius - distance) / _explosionRadius;
//			float damage = relativeDistance * 100; // Asignar daño relativo a la distancia
//			return Mathf.Max(0f, damage);
//		}
//		#endregion

//	}
//}
