using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Boss/Attacks/Projectile Burst")]
public class BossProjectileAttackSO : BossAttackSO
{
    public GameObject bulletPrefab;
    public int projectileCount = 1;
    public float timeBetweenShots = 0.15f;
    public float bulletSpeed = 18f;
    public float spreadAngle = 0f; // 0 = tiro preciso, >0 = dispersión en grados
    public bool trackPlayerDuringBurst = true; // Si es true, el jefe gira siguiendo al jugador entre balas
    public float recoveryTime = 0.4f;

    public override IEnumerator Execute(BossController boss)
    {
        AudioManager.Instance?.PlaySFX(telegraphSFX);

        boss.LookAtPlayer();
        yield return new WaitForSeconds(telegraphDuration);

        for (int i = 0; i < projectileCount; i++)
        {
            if (i == 0 || trackPlayerDuringBurst)
            {
                boss.LookAtPlayer();
            }

            if (bulletPrefab != null)
            {
                Transform origin = boss.FirePoint != null ? boss.FirePoint : boss.transform;

                // Aplicar dispersión aleatoria en el eje Y (horizontal)
                float randomSpread = Random.Range(-spreadAngle, spreadAngle);
                Quaternion shotRotation = origin.rotation * Quaternion.Euler(0f, randomSpread, 0f);

                GameObject bullet = Instantiate(bulletPrefab, origin.position, shotRotation);
                AudioManager.Instance?.PlaySFX(attackSFX);

                BalaEnemiga balaScript = bullet.GetComponent<BalaEnemiga>();
                if (balaScript != null)
                {
                    balaScript.Daño = Mathf.RoundToInt(damage);
                }

                Rigidbody rb = bullet.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.linearVelocity = bullet.transform.forward * bulletSpeed;
                }
            }

            // Esperar entre balas (excepto después de la última)
            if (i < projectileCount - 1 && timeBetweenShots > 0f)
            {
                yield return new WaitForSeconds(timeBetweenShots);
            }
        }

        yield return new WaitForSeconds(recoveryTime);
    }
}