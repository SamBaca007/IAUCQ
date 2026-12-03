using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Boss/Attacks/Basic Melee")]
public class BossBasicMeleeAttackSO : BossAttackSO
{
    public float pullbackDistance = 0.6f; // Qué tanto se hace hacia atrás para tomar impulso
    public float lungeDistance = 2.2f;    // Qué tanto se avienta hacia adelante
    public float lungeDuration = 0.15f;   // Duración del golpe (rápido y seco)
    public float hitRadius = 1.6f;
    public float knockbackForce = 10f;    // Empujón ligero para que se sienta el impacto
    public float knockbackDuration = 0.15f;
    public float recoveryTime = 0.4f;

    public override IEnumerator Execute(BossController boss)
    {
        // 1. Apuntar al jugador y fijar dirección
        boss.LookAtPlayer();
        Vector3 attackDir = boss.transform.forward;
        attackDir.y = 0f;
        attackDir.Normalize();

        // 2. Fase de impulso (retrocede ligeramente durante telegraphDuration)
        float timer = 0f;
        float windupTime = Mathf.Max(0.15f, telegraphDuration);
        float pullbackSpeed = pullbackDistance / windupTime;

        AudioManager.Instance?.PlaySFX(telegraphSFX);
        while (timer < windupTime)
        {
            boss.Agent.Move(-attackDir * pullbackSpeed * Time.deltaTime);
            timer += Time.deltaTime;
            yield return null;
        }

        // 3. Fase de embestida (se lanza rápido hacia adelante)
        timer = 0f;
        bool hasHitPlayer = false;
        float lungeSpeed = lungeDistance / lungeDuration;

        if (attackVfxPrefab != null)
            Instantiate(attackVfxPrefab, boss.transform.position + attackDir * 1f, Quaternion.LookRotation(attackDir));
        AudioManager.Instance?.PlaySFX(attackSFX);

        while (timer < lungeDuration)
        {
            boss.Agent.Move(attackDir * lungeSpeed * Time.deltaTime);

            // Revisa impacto un poco enfrente del jefe
            Vector3 hitCenter = boss.transform.position + attackDir * 0.8f;
            if (!hasHitPlayer && Physics.CheckSphere(hitCenter, hitRadius, boss.PlayerLayer))
            {
                boss.DamagePlayer(damage);
                boss.ApplyKnockbackToPlayer(attackDir, knockbackForce, knockbackDuration);
                hasHitPlayer = true;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(recoveryTime);
    }
}