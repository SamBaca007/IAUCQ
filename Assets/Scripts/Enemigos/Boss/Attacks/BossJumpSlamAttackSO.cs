using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Boss/Attacks/Jump Slam Ultimate")]
public class BossJumpSlamAttackSO : BossAttackSO
{
    public float radius = 6f;
    public float jumpHeight = 6f;
    public float jumpDuration = 0.8f;
    public bool leapToPlayer = true;
    public float knockbackForce = 20f;
    public float knockbackDuration = 0.3f;
    public float recoveryTime = 0.6f;
    [Range(0f, 3f)] public float slamVolume = 1.8f;

    public override IEnumerator Execute(BossController boss)
    {
        boss.LookAtPlayer();

        // 1. Guardar la posición objetivo al activarse el ataque
        Vector3 targetPos = leapToPlayer ? boss.Player.position : boss.transform.position;

        // 2. Instanciar el círculo estático en la última posición del jugador
        AudioManager.Instance?.PlaySFX(telegraphSFX);
        GameObject telegraph = null;
        if (telegraphPrefab != null)
        {
            Vector3 spawnPos = new Vector3(targetPos.x, 0.05f, targetPos.z);
            telegraph = Instantiate(telegraphPrefab, spawnPos, Quaternion.identity);

            float diameter = radius * 2f;
            telegraph.transform.localScale = new Vector3(diameter, telegraph.transform.localScale.y, diameter);
        }

        // 3. Pausa de aviso antes de despegar
        yield return new WaitForSeconds(telegraphDuration);

        // 4. Salto parabólico hacia el círculo
        Vector3 startPos = boss.transform.position;
        targetPos.y = startPos.y;

        boss.Agent.updatePosition = false;
        float timer = 0f;

        while (timer < jumpDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / jumpDuration);

            Vector3 currentPos = Vector3.Lerp(startPos, targetPos, t);
            currentPos.y = startPos.y + Mathf.Sin(t * Mathf.PI) * jumpHeight;
            boss.transform.position = currentPos;

            yield return null;
        }

        // 5. Aterrizaje e impacto
        boss.transform.position = targetPos;
        boss.Agent.Warp(targetPos);
        boss.Agent.updatePosition = true;

        if (telegraph != null) Destroy(telegraph);

        if (Physics.CheckSphere(boss.transform.position, radius, boss.PlayerLayer))
        {
            boss.DamagePlayer(damage);
            Vector3 pushDir = boss.Player.position - boss.transform.position;
            pushDir.y = 0f;
            if (pushDir.sqrMagnitude < 0.01f) pushDir = boss.transform.forward;
            boss.ApplyKnockbackToPlayer(pushDir, knockbackForce, knockbackDuration);
        }

        if (attackVfxPrefab != null)
            Instantiate(attackVfxPrefab, boss.transform.position, Quaternion.identity);
        AudioManager.Instance?.PlaySFX(attackSFX, slamVolume);

        yield return new WaitForSeconds(recoveryTime);
    }
}