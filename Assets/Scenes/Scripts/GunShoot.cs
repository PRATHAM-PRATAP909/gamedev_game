using UnityEngine;

public class GunShoot : MonoBehaviour
{
    public Camera fpsCam;
    public float range = 100f;
    public int damage = 1;

    public float fireRate = 0.2f; // prevents double shots
    private float lastShotTime = 0f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time > lastShotTime)
        {
            lastShotTime = Time.time;
            Shoot();
        }
    }

    void Shoot()
    {
        RaycastHit hit;

        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
        {
            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }
}