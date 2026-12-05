// Unity 2022+, C#, Weapon system
// Attach ke Player

using UnityEngine;
using System.Collections;

public class WeaponSystem : MonoBehaviour
{
    [System.Serializable]
    public class Weapon
    {
        public string name;
        public GameObject model;
        public GameObject projectilePrefab;
        public Transform muzzle;
        public int ammo;
        public int maxAmmo;
        public int magSize;
        public int currentMag;
        public float fireRate;
        public float damage;
        public bool isAutomatic;
        public AudioClip shootSound;
        public AudioClip reloadSound;
    }

    [Header("Weapons")]
    public Weapon[] weapons;
    public int currentWeaponIndex = 0;

    [Header("References")]
    public AudioSource audioSource;
    public ParticleSystem muzzleFlash;

    private Weapon current;
    private float nextFireTime = 0f;
    private bool isReloading = false;

    void Start()
    {
        EquipWeapon(0);
    }

    void Update()
    {
        current = weapons[currentWeaponIndex];
    }

    public void Shoot()
    {
        if (isReloading) return;
        if (Time.time < nextFireTime) return;
        if (current.currentMag <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        nextFireTime = Time.time + 1f / current.fireRate;
        current.currentMag--;

        if (current.projectilePrefab != null && current.muzzle != null)
        {
            GameObject proj = Instantiate(
                current.projectilePrefab,
                current.muzzle.position,
                current.muzzle.rotation);
            proj.GetComponent<Projectile>()?.Init(current.damage);
        }

        muzzleFlash?.Play();
        if (current.shootSound != null)
            audioSource.PlayOneShot(current.shootSound);
    }

    public IEnumerator Reload()
    {
        if (current.ammo <= 0) yield break;
        isReloading = true;

        if (current.reloadSound != null)
            audioSource.PlayOneShot(current.reloadSound);

        yield return new WaitForSeconds(1.5f);

        int needed = current.magSize - current.currentMag;
        int available = Mathf.Min(needed, current.ammo);
        current.currentMag += available;
        current.ammo -= available;

        isReloading = false;
    }

    public void SwitchWeapon(int index)
    {
        if (index < 0 || index >= weapons.Length) return;
        weapons[currentWeaponIndex].model?.SetActive(false);
        currentWeaponIndex = index;
        EquipWeapon(index);
    }

    void EquipWeapon(int index)
    {
        current = weapons[index];
        current.model?.SetActive(true);
    }
}
