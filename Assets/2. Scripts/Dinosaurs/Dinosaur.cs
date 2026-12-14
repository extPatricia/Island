using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;


namespace Deforestation.Dinosaurs
{
	[RequireComponent(typeof(HealthSystem))]
	[RequireComponent (typeof(NavMeshAgent))]
	public abstract class Dinosaur : MonoBehaviour
	{
		protected enum DinosaurState
		{
			Idle,
			Chase,
			Attack
		}

		#region Properties
		public HealthSystem HealthSystem => _healthSystem;

		protected virtual Transform GetTarget()
		{
			return null;
		}
		protected virtual void DealDamage(Transform target) { }
		#endregion

		#region Fields
		[Header("Detection")]
		[SerializeField] protected float _distanceDetection = 40f;
		[SerializeField] protected float _attackDetection = 10f;

		[Header("Line Of Sight")]
		[SerializeField] private LayerMask _obstacleMask;
		[SerializeField] private float _eyeHeight = 1.5f;
		[SerializeField] private float _targetHeight = 1f;

		[Header("Attack")]
		[SerializeField] protected float _attackTime = 2f;
		[SerializeField] protected float _attackDamage = 5f;
		protected float _attackColdDown;

		[Header("Idle")]
		[SerializeField] protected float _patrolRadius = 20f;
		[SerializeField] protected float _idleTime = 20f;
		[SerializeField] protected float _idleTimer;
		protected bool _walking = false;

		protected HealthSystem _healthSystem;
		protected Animator _anim;
		protected NavMeshAgent _navMeshAgent;
		protected DinosaurState _state;

		private Vector3 _spawnPoint;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			_healthSystem = GetComponent<HealthSystem>();
			_anim = GetComponent<Animator>();
			_navMeshAgent = GetComponent<NavMeshAgent>(); 
			_healthSystem.OnDeath += HandleDeath;
		}
		// Start is called before the first frame update
		void Start()
		{
			_attackColdDown = _attackTime;
			_spawnPoint = transform.position; 
		}

		// Update is called once per frame
		void Update()
		{
			Transform target = GetTarget();

			if (target == null)
				return;

			if (!CanSeeTarget(target))
			{
				if (_state != DinosaurState.Idle)
					ChangeState(DinosaurState.Idle);

				return;
			}

			float distance = Vector3.Distance(transform.position, target.position);

			switch (_state)
			{
				case DinosaurState.Chase:
					UpdateChase(distance, target);
					break;
				case DinosaurState.Attack:
					UpdateAttack(distance, target);
					break;
				case DinosaurState.Idle:
					UpdateIdle(distance, target);
					break;
			}


		}
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		protected virtual void UpdateChase(float distance, Transform target)
		{
			_navMeshAgent.SetDestination(target.position);

			if (distance < _attackDetection)
			{
				ChangeState(DinosaurState.Attack);
				return;
			}
			if (distance > _distanceDetection)
			{
				ChangeState(DinosaurState.Idle);
			}
		}

		protected virtual void UpdateAttack(float distance, Transform target)
		{
			_navMeshAgent.SetDestination(target.position);

			_attackColdDown -= Time.deltaTime;

			if (_attackColdDown <= 0f)
			{
				_attackColdDown = _attackTime;
				DealDamage(target);
			}
			
			if (distance > _attackDetection)
			{
				ChangeState(DinosaurState.Chase);
			}
		}

		protected virtual void UpdateIdle(float distance, Transform target)
		{

			if (distance < _distanceDetection)
			{
				ChangeState(DinosaurState.Chase);
				return;
			}

		}

		protected virtual void ChangeState(DinosaurState newState)
		{
			_state = newState;
			switch (_state)
			{
				case DinosaurState.Chase:
					_navMeshAgent.isStopped = false;
					_anim.SetBool("Run", true);
					_anim.SetBool("Attack", false);
					break;
				case DinosaurState.Attack:
					_navMeshAgent.isStopped = true;
					_anim.SetBool("Run", false);
					_anim.SetBool("Attack", true);
					break;
				case DinosaurState.Idle:
					_navMeshAgent.isStopped = true;
					_navMeshAgent.ResetPath();
					_anim.SetBool("Run", false);
					_anim.SetBool("Attack", false);
					break;
			}
		}
		private void MoveToRandomPatrolPoint()
		{
			Debug.Log("Moving to random patrol point");
			Vector3 randomPoint = _spawnPoint + UnityEngine.Random.insideUnitSphere * _patrolRadius;

			if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, _patrolRadius, NavMesh.AllAreas))
			{
				_navMeshAgent.isStopped = false;
				_navMeshAgent.SetDestination(hit.position);
			}

		}
		private void HandleDeath()
		{
			_anim.SetTrigger("Die");
			_navMeshAgent.enabled = false;
			enabled = false;
			
			WaveManager.Instance.EnemyDead();
			Destroy(gameObject, 20f);
		}

		private bool CanSeeTarget(Transform target)
		{
			Vector3 origin = transform.position + Vector3.up * _eyeHeight;
			Vector3 destination = target.position + Vector3.up * _targetHeight;

			Vector3 direction = destination - origin;
			float distance = direction.magnitude;

			if (Physics.Raycast(
				origin,
				direction.normalized,
				distance,
				_obstacleMask,
				QueryTriggerInteraction.Ignore))
			{
				return false;
			}

			return true;
		}

		private void OnDrawGizmosSelected()
		{
			Gizmos.color = Color.yellow;
			Gizmos.DrawWireSphere(transform.position, _distanceDetection);

			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(transform.position, _attackDetection);
		}
		#endregion

	}
}