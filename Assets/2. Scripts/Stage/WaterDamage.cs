using UnityEngine;
using System;

namespace Deforestation
{
	public class WaterDamage : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[SerializeField] private float damagePerSecond = 10f;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			
		}
		// Start is called before the first frame update
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{

		}
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		private void OnTriggerStay(Collider other)
		{
			HealthSystem healthSystem = other.GetComponent<HealthSystem>();

			if (healthSystem == null || healthSystem.IsDead)
				return;
			
			healthSystem.TakeDamage(damagePerSecond * Time.deltaTime);

		}
		#endregion

	}
}