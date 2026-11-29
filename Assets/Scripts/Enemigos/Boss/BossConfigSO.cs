using UnityEngine;

public enum CombatMode { Melee, Ranged }

[CreateAssetMenu(fileName = "BossConfig", menuName = "Boss/Config")]
public class BossConfigSO : ScriptableObject
{
    [Header("Rangos y Cambio de Modalidad")]
    public float meleeRange = 6f;
    public float modeSwitchDelay = 4f; // 4 segundos fuera de rango antes de cambiar

    [Header("Reglas de Combate")]
    public float attackCooldown = 5f;  // 5 segundos entre ataques
    public int maxConsecutiveSameAttack = 2;
}