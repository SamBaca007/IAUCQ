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
    [Range(0f, 6f)] public float jumpVolume = 2f;
    public GameObject groundCrackPrefab;

    public override IEnumerator Execute(BossController boss)
    {
        boss.LookAtPlayer();

        // 1. Guardar la posición objetivo al activarse el ataque
        Vector3 targetPos = leapToPlayer ? boss.Player.position : boss.transform.position;

        // 2. Instanciar el círculo estático en la última posición del jugador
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
        AudioManager.Instance?.PlaySFX(telegraphSFX, jumpVolume);
        Vector3 startPos = boss.transform.position;
        targetPos.y = startPos.y;

        boss.Agent.updatePosition = false;
        boss.PlayAnimationTrigger("Land"); // <-- Disparar al despegar para que el impacto coincida con el final del salto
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
        Physics.SyncTransforms(); // Sincroniza la nueva posición del collider de inmediato

        if (telegraph != null) Destroy(telegraph);

        if (Physics.CheckSphere(boss.transform.position, radius, boss.PlayerLayer))
        {
            boss.DamagePlayer(damage);

            Vector3 pushDir = boss.Player.position - boss.transform.position;
            pushDir.y = 0f;

            // Si el jugador estaba exactamente en el centro (quieto), empujarlo hacia atrás
            if (pushDir.sqrMagnitude < 0.05f)
            {
                pushDir = -boss.transform.forward;
            }
            pushDir.Normalize();

            // Despegar físicamente al jugador fuera del collider del jefe para evitar que se atasquen
            float minSeparation = 2.2f;
            if (Vector3.Distance(boss.transform.position, boss.Player.position) < minSeparation)
            {
                Vector3 safePos = boss.transform.position + pushDir * minSeparation;
                safePos.y = boss.Player.position.y;
                boss.Player.position = safePos;
            }

            boss.ApplyKnockbackToPlayer(pushDir, knockbackForce, knockbackDuration);
        }

        if (groundCrackPrefab != null)
        {
            Vector3 crackPos = new Vector3(boss.transform.position.x, 0.1f, boss.transform.position.z);
            // Rotación aleatoria en Y para que las grietas no se vean idénticas cada vez
            Quaternion randomRot = Quaternion.Euler(90f, Random.Range(0f, 360f), 0f);
            GameObject cracks = Instantiate(groundCrackPrefab, crackPos, randomRot);

            float diameter = radius * 2f;
            cracks.transform.localScale = new Vector3(diameter, diameter, 1f);
        }

        if (attackVfxPrefab != null)
            Instantiate(attackVfxPrefab, boss.transform.position, Quaternion.identity);
        AudioManager.Instance?.PlaySFX(attackSFX, slamVolume);

        yield return new WaitForSeconds(recoveryTime);
    }
}