using UnityEngine;
using System;

namespace Deforestation.Dinosaurs
{

	public class Raptor : Dinosaur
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