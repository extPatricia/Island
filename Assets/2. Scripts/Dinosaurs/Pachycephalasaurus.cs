using UnityEngine;
using System;
using UnityEngine.AI;

namespace Deforestation.Dinosaurs
{

	public class Pachycephalasaurus : Dinosaur
	{
		protected override Transform GetTarget()
		{
			return GameController.Instance.CharacterController.transform;
		}

		protected override void DealDamage(Transform target)
		{
			if (target == GameController.Instance.CharacterController.transform)
			{
				GameController.Instance.PlayerHealth.TakeDamage(_attackDamage);
			}
		}

	}
}