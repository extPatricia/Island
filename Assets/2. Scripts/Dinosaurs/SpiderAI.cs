using Deforestation;
using Deforestation.Dinosaurs;
using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(HealthSystem))]
[RequireComponent(typeof(NavMeshAgent))]
public class SpiderAI : MonoBehaviour
{
	private enum SpiderState
	{
		Idle,
		Chase,
		Attack
	}

	#region Properties
	public HealthSystem HealthSystem => _healthSystem;
	#endregion

	#region Fields
	[Header("Detection")]
	[SerializeField] private float _distanceDetection = 20f;
	[SerializeField] private float _attackDetection = 2f;

	[Header("Line Of Sight")]
	[SerializeField] private LayerMask _obstacleMask;
	[SerializeField] private float _eyeHeight = 1.5f;
	[SerializeField] private float _targetHeight = 1f;

	[Header("Attack")]
	[SerializeField] private float _attackTime = 2f;
	[SerializeField] private float _attackDamage = 5f;

	[Header("Animations")]
	[SerializeField] private Animation _animation;
	[SerializeField] private string _idleAnimation = "idle";
	[SerializeField] private string _runAnimation = "run";
	[SerializeField] private string _attackAnimation = "attack1";
	[SerializeField] private string _deathAnimation = "death1";

	private HealthSystem _healthSystem;
	private NavMeshAgent _agent;
	private SpiderState _state = SpiderState.Idle;
	private float _attackCooldown;
	#endregion

	#region Unity Callbacks
	private void Awake()
	{
		_healthSystem = GetComponent<HealthSystem>();
		_agent = GetComponent<NavMeshAgent>();
		_healthSystem.OnDeath += HandleDeath;
	}
	// Start is called before the first frame update
	void Start()
    {
        _attackCooldown = _attackTime;
		PlayAnimation(_idleAnimation);
	}

    // Update is called once per frame
    void Update()
    {
		if (_animation == null || _agent == null)
			return;

		Transform target = GetTarget();

		if (target == null)
			return;

		if (!CanSeeTarget(target))
		{
			ChangeState(SpiderState.Idle);
			return;
		}

		float distance = Vector3.Distance(transform.position, target.position );

		if (distance > _distanceDetection)
		{
			ChangeState(SpiderState.Idle);
			return;
		}

		if (distance <= _attackDetection)
		{
			ChangeState(SpiderState.Attack);
			UpdateAttack(target);
		}
		else
		{
			ChangeState(SpiderState.Chase);
			_agent.isStopped = false;
			_agent.SetDestination(target.position);
		}
	}
	#endregion

	#region Public Methods
	#endregion

	#region Private Methods
	private Transform GetTarget()
	{
		return GameController.Instance.CharacterController.transform;
	}

	private void UpdateAttack(Transform target)
	{
		_agent.isStopped = true;
		_agent.ResetPath();

		Vector3 direction = target.position - transform.position;
		direction.y = 0f;

		if (direction.sqrMagnitude > 0.001f)
		{
			Quaternion rotation = Quaternion.LookRotation(direction);
			transform.rotation = Quaternion.Slerp(
				transform.rotation,
				rotation,
				8f * Time.deltaTime
			);
		}

		_attackCooldown -= Time.deltaTime;

		if (_attackCooldown <= 0f)
		{
			_attackCooldown = _attackTime;
			PlayAnimation(_attackAnimation);
			DealDamage(target);
		}
	}

	private void DealDamage(Transform target)
	{
		GameController.Instance.PlayerHealth.TakeDamage(_attackDamage);
	}

	private void ChangeState(SpiderState newState)
	{
		if (_state == newState)
			return;

		_state = newState;

		switch (_state)
		{
			case SpiderState.Idle:
				_agent.isStopped = true;
				_agent.ResetPath();
				PlayAnimation(_idleAnimation);
				break;

			case SpiderState.Chase:
				_agent.isStopped = false;
				PlayAnimation(_runAnimation);
				break;

			case SpiderState.Attack:
				_agent.isStopped = true;
				PlayAnimation(_attackAnimation);
				break;
		}
	}

	private void PlayAnimation(string animationName)
	{
		if (_animation != null &&
			_animation.GetClip(animationName) != null &&
			!_animation.IsPlaying(animationName))
		{
			_animation.CrossFade(animationName, 0.15f);
		}
	}
	private void HandleDeath()
	{
		enabled = false;

		_agent.isStopped = true;
		_agent.ResetPath();
		_agent.enabled = false;

		if (_animation != null &&
			_animation.GetClip(_deathAnimation) != null)
		{
			_animation.CrossFade(_deathAnimation, 0.15f);

			AnimationClip clip = _animation.GetClip(_deathAnimation);
			Destroy(gameObject, clip.length);
		}
		else
		{
			Destroy(gameObject, 2f);
		}

		WaveManager.Instance.EnemyDead();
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
