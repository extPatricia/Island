using System;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class FishAI : MonoBehaviour
{
	#region Properties
	#endregion

	#region Fields
	[SerializeField] private BoxCollider _swimArea;

	[Header("Movement Settings")]
	[SerializeField] private float _minSwimSpeed = 1f;
	[SerializeField] private float _maxSwimSpeed = 3f;
	[SerializeField] private float _rotationSpeed = 2f;
	[SerializeField] private float _arrivalDistance = 0.5f;
	//[SerializeField] private float _

	private Vector3 _targetPosition;
	private float _currentSwimSpeed;
	#endregion

	#region Unity Callbacks
	// Start is called before the first frame update
	void Start()
    {
		if (_swimArea == null)
			return;

		// Set a random target position within the swim area
		GetNewRandomTargetPosition();
	}

	// Update is called once per frame
	void Update()
    {
		if (!_swimArea.bounds.Contains(transform.position))
		{
			GetNewRandomTargetPosition();
		}

		Vector3 direction = _targetPosition - transform.position;

		if (direction.magnitude <= _arrivalDistance)
		{
			GetNewRandomTargetPosition();
			return;
		}

		// Move the fish
		Quaternion targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
		transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
		transform.position += transform.forward * _currentSwimSpeed * Time.deltaTime;
	}
	#endregion

	#region Public Methods
	#endregion

	#region Private Methods
	private void GetNewRandomTargetPosition()
	{
		Vector3 localPoint = new Vector3(
			   Random.Range(-0.5f, 0.5f),
			   Random.Range(-0.5f, 0.5f),
			   Random.Range(-0.5f, 0.5f)
		   );

		Vector3 localPosition = _swimArea.center + Vector3.Scale(localPoint, _swimArea.size);

		_targetPosition = _swimArea.transform.TransformPoint(localPosition);

		_currentSwimSpeed = Random.Range(_minSwimSpeed, _maxSwimSpeed);
	}
	private void OnDrawGizmosSelected()
	{
		if (_swimArea != null)
		{
			Gizmos.color = Color.cyan;
			Gizmos.DrawWireCube(_swimArea.bounds.center, _swimArea.bounds.size);
		}
	}
	#endregion

}
