using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Boss/Attacks/Spin AoE")]
public class BossSpinAttackSO : BossAttackSO
{
    public float radius = 4f;
    public float spinDuration = 0.8f;
    public float spinSpeed = 1080f; // Grados por segundo (3 vueltas por segundo)
    public float recoveryTime = 0.4f;
    public int sfxCount = 2; // Cuántas veces suena durante el giro

    public override IEnumerator Execute(BossController boss)
    {
        boss.LookAtPlayer();

        // 1. Instanciar el círculo y sonar aviso
        AudioManager.Instance?.PlaySFX(telegraphSFX);
        GameObject telegraph = null;
        if (telegraphPrefab != null)
        {
            Vector3 spawnPos = new Vector3(boss.transform.position.x, 0.05f, boss.transform.position.z);
            telegraph = Instantiate(telegraphPrefab, spawnPos, Quaternion.identity);

            float diameter = radius * 2f;
            telegraph.transform.localScale = new Vector3(diameter, telegraph.transform.localScale.y, diameter);
        }

        // 2. Mantenerlo pegado al centro del jefe durante todo el aviso
        float prepTimer = 0f;
        while (prepTimer < telegraphDuration)
        {
            if (telegraph != null)
                telegraph.transform.position = new Vector3(boss.transform.position.x, 0.05f, boss.transform.position.z);

            prepTimer += Time.deltaTime;
            yield return null;
        }

        // 3. Destruirlo justo antes de empezar a girar
        if (telegraph != null) Destroy(telegraph);

        // 4. Ejecución: giro rápido
        float timer = 0f;
        bool hasHitPlayer = false;

        int sfxPlayed = 0;
        float sfxInterval = sfxCount > 0 ? spinDuration / sfxCount : spinDuration;
        float nextSfxTime = 0f;

        if (attackVfxPrefab != null)
            Instantiate(attackVfxPrefab, boss.transform.position, Quaternion.identity);

        while (timer < spinDuration)
        {
            boss.transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime);

            if (sfxPlayed < sfxCount && timer >= nextSfxTime)
            {
                AudioManager.Instance?.PlaySFX(attackSFX);
                sfxPlayed++;
                nextSfxTime += sfxInterval;
            }

            if (!hasHitPlayer && Physics.CheckSphere(boss.transform.position, radius, boss.PlayerLayer))
            {
                boss.DamagePlayer(damage);
                hasHitPlayer = true;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(recoveryTime);
    }
}