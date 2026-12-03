using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Boss/Attacks/Laser Ultimate")]
public class BossLaserAttackSO : BossAttackSO
{
    public float range = 25f;
    public float lockTime = 0.4f;     // Tiempo que la línea se queda quieta antes de disparar
    public float fireDuration = 0.6f; // Tiempo que dura el rayo grueso activo
    public float aimWidth = 0.1f;     // Grosor de la línea al apuntar
    public float fireWidth = 1.2f;    // Grosor del láser al disparar
    public float recoveryTime = 0.5f;
    [Range(0f, 1f)] public float chargeVolume = 0.5f;
    [Range(0f, 1f)] public float fireVolume = 0.6f;
    public override IEnumerator Execute(BossController boss)
    {
        Transform origin = boss.FirePoint != null ? boss.FirePoint : boss.transform;

        GameObject laserObj = null;
        LineRenderer line = null;

        if (telegraphPrefab != null)
        {
            laserObj = Instantiate(telegraphPrefab, origin.position, Quaternion.identity);
            line = laserObj.GetComponent<LineRenderer>();

            if (line != null)
            {
                line.useWorldSpace = true;
                line.positionCount = 2;
                line.startWidth = aimWidth;
                line.endWidth = aimWidth;
            }
        }

        // FASE 1: Carga y seguimiento al jugador (ej. 3 a 4 segundos en telegraphDuration)
        AudioSource chargeAudio = AudioManager.Instance?.PlayStoppableSFX(telegraphSFX, chargeVolume);

        float timer = 0f;
        while (timer < telegraphDuration)
        {
            boss.LookAtPlayer();

            if (line != null)
            {
                Vector3 startPos = origin.position;
                Vector3 endPos = startPos + origin.forward * range;
                line.SetPosition(0, startPos);
                line.SetPosition(1, endPos);
            }

            timer += Time.deltaTime;
            yield return null;
        }

        // FASE 2: Fijar objetivo (el jefe deja de girar y la línea se queda quieta)
        if (chargeAudio != null) chargeAudio.Stop();

        Vector3 lockedStartPos = origin.position;
        Vector3 lockedDir = origin.forward;

        yield return new WaitForSeconds(lockTime);
        AudioManager.Instance?.PlaySFX(attackSFX);

        // FASE 3: Disparo (la línea se vuelve gruesa y hace daño)
        if (line != null)
        {
            line.startWidth = fireWidth;
            line.endWidth = fireWidth;
        }

        if (attackVfxPrefab != null)
            Instantiate(attackVfxPrefab, lockedStartPos, Quaternion.LookRotation(lockedDir));

        float fireTimer = 0f;
        bool hasHitPlayer = false;
        float beamRadius = fireWidth * 0.5f;

        while (fireTimer < fireDuration)
        {
            if (!hasHitPlayer && Physics.SphereCast(lockedStartPos, beamRadius, lockedDir, out RaycastHit hit, range, boss.PlayerLayer))
            {
                boss.DamagePlayer(damage);
                hasHitPlayer = true;
            }

            fireTimer += Time.deltaTime;
            yield return null;
        }

        // Limpieza
        if (laserObj != null) Destroy(laserObj);

        yield return new WaitForSeconds(recoveryTime);
    }
}