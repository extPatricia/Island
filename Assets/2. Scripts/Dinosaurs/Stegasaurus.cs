using UnityEngine;
using System;
using Random = UnityEngine.Random;
using UnityEngine.AI;
using TMPro;

namespace Deforestation.Dinosaurs
{
	public class Stegasaurus : Dinosaur
	{
		protected override Transform GetTarget()
		{
			return null; // Stegasaurus does not have a specific target
		}

		protected override void DealDamage(Transform target) { }
	
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private float _radius = 100f;
		#endregion

		#region Unity Callbacks
		// Start is called before the first frame update
		void Start()
		{
			_healthSystem.OnHealthChanged += Damage;
		}

		// Update is called once per frame
		void Update()
		{
			if (!_navMeshAgent.pathPending)
			{ // Asegura que el agente haya calculado el camino
				if (_navMeshAgent.remainingDistance <= _navMeshAgent.stoppingDistance)
				{ // Comprueba si la distancia restante es menor que la distancia de parada
					if (!_navMeshAgent.hasPath || _navMeshAgent.velocity.sqrMagnitude == 0f)
					{
						_anim.SetBool("Fleeing", false);

					}
				}
			}
		}
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		private void Damage(float obj)
		{
			MoveToRandomZone();
		}
		private void MoveToRandomZone()
		{
			Vector3 randomPosition = Random.insideUnitSphere * _radius;
			randomPosition += transform.position;            

			NavMeshHit hit;
			if (NavMesh.SamplePosition(randomPosition, out hit, _radius, 1))
			{
				if (!_navMeshAgent.isActiveAndEnabled)
				{
					Debug.LogWarning("NavMeshAgent desactivado");
					return;
				}

				if (!_navMeshAgent.isOnNavMesh)
				{
					Debug.LogWarning("El dinosaurio no está sobre el NavMesh");
					return;
				}

				_navMeshAgent.SetDestination(hit.position);  
			}

			_anim.SetBool("Fleeing", true);
		}
		#endregion

	}
}