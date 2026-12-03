using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Boss/Attacks/Dash")]
public class BossDashAttackSO : BossAttackSO
{
    public float dashSpeed = 20f;
    public float dashDuration = 0.4f;
    public float knockbackForce = 14f;
    public float knockbackDuration = 0.2f;
    public float hitRadius = 1.5f;
    public float recoveryTime = 0.5f;

    public override IEnumerator Execute(BossController boss)
    {
        // 1. Apuntar al jugador y fijar la dirección del Dash
        boss.LookAtPlayer();
        Vector3 dashDir = boss.transform.forward;
        dashDir.y = 0f;
        dashDir.Normalize();

        float dashDistance = dashSpeed * dashDuration;

        // 2. Instanciar el rectángulo desde el jefe hasta el final del recorrido
        AudioManager.Instance?.PlaySFX(telegraphSFX);
        GameObject telegraph = null;
        if (telegraphPrefab != null)
        {
            Vector3 centerPos = boss.transform.position + dashDir * (dashDistance * 0.5f);
            centerPos.y = 0.05f;

            telegraph = Instantiate(telegraphPrefab, centerPos, Quaternion.LookRotation(dashDir));

            float width = hitRadius * 2f;
            telegraph.transform.localScale = new Vector3(width, telegraph.transform.localScale.y, dashDistance);
        }

        // 3. Esperar el tiempo de aviso
        yield return new WaitForSeconds(telegraphDuration);

        if (telegraph != null) Destroy(telegraph);

        // 4. Ejecutar el Dash
        float timer = 0f;
        bool hasHitPlayer = false;

        if (attackVfxPrefab != null)
            Instantiate(attackVfxPrefab, boss.transform.position, Quaternion.LookRotation(dashDir));
        AudioManager.Instance?.PlaySFX(attackSFX);

        while (timer < dashDuration)
        {
            boss.Agent.Move(dashDir * dashSpeed * Time.deltaTime);

            if (!hasHitPlayer && Physics.CheckSphere(boss.transform.position, hitRadius, boss.PlayerLayer))
            {
                boss.DamagePlayer(damage);
                // Calcular hacia qué lado del jefe está el jugador (izquierda o derecha)
                Vector3 toPlayer = boss.Player.position - boss.transform.position;
                toPlayer.y = 0f;

                Vector3 lateralDir = Vector3.Cross(Vector3.up, dashDir).normalized;
                float side = Vector3.Dot(toPlayer, lateralDir) >= 0f ? 1f : -1f;

                // Combinar empuje lateral fuerte + un poco de impulso hacia adelante
                Vector3 knockbackDir = (lateralDir * side + dashDir * 0.45f).normalized;

                boss.ApplyKnockbackToPlayer(knockbackDir, knockbackForce, knockbackDuration);
                hasHitPlayer = true;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(recoveryTime);
    }
}