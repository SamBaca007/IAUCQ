using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Boss/Attacks/Grenade AoE")]
public class BossGrenadeAttackSO : BossAttackSO
{
    public GameObject grenadePrefab;
    public float radius = 4f;
    public float arcHeight = 5f;        // Qué tan alto sube la granada
    public float flightDuration = 0.8f; // Tiempo que tarda en llegar al suelo
    public float detonationDelay = 0.15f; // Pausa breve al caer antes de explotar (0 = instantáneo)
    public float knockbackForce = 18f;
    public float knockbackDuration = 0.25f;
    public float recoveryTime = 0.5f;

    public override IEnumerator Execute(BossController boss)
    {
        boss.LookAtPlayer();

        // 1. Fijar el punto donde caerá la granada
        Vector3 targetPos = boss.Player.position;
        Vector3 groundPos = new Vector3(targetPos.x, 0.05f, targetPos.z);

        // 2. Instanciar el círculo de telegrafiado en el suelo
        GameObject telegraph = null;
        if (telegraphPrefab != null)
        {
            telegraph = Instantiate(telegraphPrefab, groundPos, Quaternion.identity);
            AudioManager.Instance?.PlaySFX(telegraphSFX);
            float diameter = radius * 2f;
            telegraph.transform.localScale = new Vector3(diameter, telegraph.transform.localScale.y, diameter);
        }

        // Pequeña pausa de preparación antes de soltarla (puedes poner telegraphDuration en 0.2)
        if (telegraphDuration > 0f)
        {
            yield return new WaitForSeconds(telegraphDuration);
        }

        // 3. Lanzar la granada en arco parabólico
        Transform origin = boss.FirePoint != null ? boss.FirePoint : boss.transform;
        Vector3 startPos = origin.position;
        Vector3 endPos = new Vector3(targetPos.x, 0.2f, targetPos.z);

        GameObject grenade = null;
        if (grenadePrefab != null)
        {
            grenade = Instantiate(grenadePrefab, startPos, Quaternion.identity);
        }

        float timer = 0f;
        while (timer < flightDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / flightDuration);

            if (grenade != null)
            {
                Vector3 currentPos = Vector3.Lerp(startPos, endPos, t);
                currentPos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
                grenade.transform.position = currentPos;

                // Girar la granada en el aire para que se sienta lanzada
                grenade.transform.Rotate(360f * Time.deltaTime, 180f * Time.deltaTime, 0f);
            }

            yield return null;
        }

        if (grenade != null) grenade.transform.position = endPos;

        // 4. Pausa opcional antes de detonar
        if (detonationDelay > 0f)
        {
            yield return new WaitForSeconds(detonationDelay);
        }

        // 5. Explosión, daño y knockback radial
        if (grenade != null) Destroy(grenade);
        if (telegraph != null) Destroy(telegraph);

        if (attackVfxPrefab != null)
            Instantiate(attackVfxPrefab, endPos, Quaternion.identity);
        AudioManager.Instance?.PlaySFX(attackSFX);

        if (Physics.CheckSphere(endPos, radius, boss.PlayerLayer))
        {
            boss.DamagePlayer(damage);

            Vector3 pushDir = boss.Player.position - endPos;
            pushDir.y = 0f;
            if (pushDir.sqrMagnitude < 0.01f) pushDir = (boss.Player.position - boss.transform.position).normalized;
            boss.ApplyKnockbackToPlayer(pushDir, knockbackForce, knockbackDuration);
        }

        yield return new WaitForSeconds(recoveryTime);
    }
}