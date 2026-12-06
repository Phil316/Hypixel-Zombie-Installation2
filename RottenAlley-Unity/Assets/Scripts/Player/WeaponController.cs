using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public Camera playerCamera;
    public float damage = 25f, range = 100f, fireRate = 8f;
    public int magazineSize = 12;
    int currentAmmo;
    public float reloadTime = 1.5f;
    public LayerMask hitMask;
    public ParticleSystem muzzleFlash;
    public AudioSource audioSource;
    public AudioClip fireSound, reloadSound;

    public event System.Action<int, int> OnAmmoChanged;
    public int CurrentAmmo => currentAmmo;
    public int MaxAmmo => magazineSize;

    float nextFireTime;
    bool isReloading;

    void Awake()
    {
        currentAmmo = magazineSize;
        OnAmmoChanged?.Invoke(currentAmmo, magazineSize);
    }

    void Update()
    {
        if (isReloading) return;

        if (Input.GetButton("Fire1") && Time.time >= nextFireTime && currentAmmo > 0)
        {
            nextFireTime = Time.time + 1f / fireRate;
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < magazineSize)
            StartCoroutine(Reload());
    }

    void Shoot()
    {
        currentAmmo--;
        OnAmmoChanged?.Invoke(currentAmmo, magazineSize);
        muzzleFlash.Play();
        audioSource.PlayOneShot(fireSound);

        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, range, hitMask))
            if (hit.collider.TryGetComponent(out IDamageable d))
                d.TakeDamage(damage);
    }

    System.Collections.IEnumerator Reload()
    {
        isReloading = true;
        audioSource.PlayOneShot(reloadSound);
        yield return new WaitForSeconds(reloadTime);
        currentAmmo = magazineSize;
        OnAmmoChanged?.Invoke(currentAmmo, magazineSize);
        isReloading = false;
    }
}
