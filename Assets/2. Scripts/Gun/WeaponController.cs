using Deforestation.Dialogue;
using Deforestation.Recolectables;
using System;
using UnityEngine;
using Deforestation.UI;

namespace Deforestation.Gun
{
	public class WeaponController : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[Header("References")]
		[SerializeField] private Camera _playerCamera;
		[SerializeField] private Transform _laserOrigin;
		[SerializeField] private GunUpgradeSystem _upgradeSystem;

		[Header("Dialogues")]
		[SerializeField] private DialogueData _insufficientMaterials;

		[Header("Laser Settings")]
		[SerializeField] private float _laserRange = 50f;
		[SerializeField] private float _damage = 10f;
		[SerializeField] private float _damageInterval = 0.2f;
		[SerializeField] private float _energyInterval = 1f;

		[Header("Laser Visual")]
		[SerializeField] private LineRenderer _laserLine;

		[Header("Weapon")]
		[SerializeField] private GameObject _weaponModel;

		[SerializeField] private UIGameController _uiGameController;

		private float _damageTimer;
		private float _energyTimer;
		private bool _isFiring;
		private bool _isEquipped;
		private bool _noEnergyReported;
		private bool _hasBeenCollected;
		#endregion

		#region Unity Callbacks
		private void Awake()
		{
			_isEquipped = false;
			_isFiring = false;
			_hasBeenCollected = false;

			if (_laserLine != null)
			{
				_laserLine.positionCount = 2;
				_laserLine.enabled = false;
			}
		}

		// Update is called once per frame
		private void Update()
		{
			if (GameController.Instance.DialogueManager.IsDialogueActive)
			{
				StopFiring();
				return;
			}

			if (!_hasBeenCollected)
				return;

			if (Input.GetKeyDown(KeyCode.Q))
			{
				if (_isEquipped)
					Holster();
				else
					DrawWeapon();

				return;
			}

			if (!_isEquipped)
				return;

			if (!Input.GetMouseButton(0))
			{
				_noEnergyReported = false;
				StopFiring();
				return;
			}

			if (!_isFiring)
				StartFiring();

			if (_isFiring)
				UpdateLaser();
		}
		#endregion

		#region Public Methods
		public void Equip()
		{
			StopFiring();
			_isEquipped = true;
			_hasBeenCollected = true;

			if (_weaponModel != null)
				_weaponModel.SetActive(true);

			UpdateEnergySlider();
		}

		public void Holster()
		{
			StopFiring();
			_isEquipped = false;
			_noEnergyReported = false;

			if (_weaponModel != null)
				_weaponModel.SetActive(false);

			_uiGameController.HideWeaponEnergy();
		}
		#endregion

		#region Private Methods
		private void DrawWeapon()
		{
			_isEquipped = true;

			if (_weaponModel != null)
				_weaponModel.SetActive(true);

			UpdateEnergySlider();

		}
		private void UpdateEnergySlider()
		{
			int current = GameController.Instance.Inventory.InventoryStack.ContainsKey(RecolectableType.CrystalBlue)
				? GameController.Instance.Inventory.InventoryStack[RecolectableType.CrystalBlue]
				: 0;

			_uiGameController.ShowWeaponEnergy(current, 100);
		}
		private void StartFiring()
		{
			if (_isFiring)
				return;

			if (!GameController.Instance.Inventory.UseResource(RecolectableType.CrystalBlue))
			{
				InsufficientMaterials();
				return;
			}

			_isFiring = true;
			_damageTimer = 0f;
			_energyTimer = 0f;

			if (_laserLine != null)
				_laserLine.enabled = true;

			GameController.Instance.AudioController.LaserSound();
		}

		private void UpdateLaser()
		{
			if (!_isFiring)
				return;

			if (_playerCamera == null || _laserOrigin == null || _laserLine == null)
			{
				StopFiring();
				return;
			}

			_energyTimer += Time.deltaTime;
			_damageTimer += Time.deltaTime;

			if (_energyTimer >= _energyInterval)
			{
				if (!GameController.Instance.Inventory.UseResource(RecolectableType.CrystalBlue))
				{
					StopFiring();
					InsufficientMaterials();
					return;
				}

				_energyTimer = 0f;

			}

			Ray ray = _playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

			bool hasHit = Physics.Raycast(ray, out RaycastHit hit, _laserRange);

			Vector3 targetPoint = hasHit
				? hit.point
				: ray.origin + ray.direction * _laserRange;

			UpdateLaserVisual(targetPoint);

			if (_damageTimer >= _damageInterval)
			{
				if (hasHit)
					ApplyDamage(hit);

				_damageTimer = 0f;
			}
		}

		private void UpdateLaserVisual(Vector3 targetPoint)
		{
			if (_laserLine == null || _laserOrigin == null)
				return;


			_laserLine.SetPosition(0, _laserOrigin.position);
			_laserLine.SetPosition(1, targetPoint);
		}

		private void ApplyDamage(RaycastHit hit)
		{
			// Rocks
			Rock rock = hit.collider.GetComponentInParent<Rock>();

			if (rock != null)
			{
				if (rock.RequireReinforcedDrill && (_upgradeSystem == null || !_upgradeSystem.HasDrillModule))
				{
					return;
				}

				HealthSystem rockHealth = rock.GetComponent<HealthSystem>();

				if (rockHealth != null)
					rockHealth.TakeDamage(_damage);

				return;
			}

			// Enemies
			if (_upgradeSystem != null && _upgradeSystem.HasCombatModule)
			{
				HealthSystem enemyHealth = hit.collider.GetComponentInParent<HealthSystem>();

				if (enemyHealth != null)
					enemyHealth.TakeDamage(_damage);
			}
		}

		private void InsufficientMaterials()
		{
			if (_noEnergyReported)
				return;

			_noEnergyReported = true;

			if (_insufficientMaterials != null && !GameController.Instance.DialogueManager.IsDialogueActive)
			{
				GameController.Instance.DialogueManager.StartDialogue(_insufficientMaterials);
			}
		}

		private void StopFiring()
		{
			_isFiring = false;
			_damageTimer = 0f;
			_energyTimer = 0f;

			if (_laserLine != null)
				_laserLine.enabled = false;

			GameController.Instance.AudioController.StopLaserSound();
		}
		#endregion

	}
}