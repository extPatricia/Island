using UnityEngine;
using System;

namespace Deforestation.Dinosaurs
{
	public class Spider : Dinosaur
	{
		protected override Transform GetTarget()
		{
			Transform player = GameController.Instance.CharacterController.transform;
			return player;
		}

		protected override void DealDamage(Transform target)
		{
			GameController.Instance.PlayerHealth.TakeDamage(_attackDamage);
			
		}

	}
}