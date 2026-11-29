using System.Collections.Generic;
using UnityEngine;

public class BossAttackSelector
{
    private BossAttackSO lastAttack;
    private int consecutiveCount = 0;
    private bool isFirstAttack = true;

    public BossAttackSO SelectAttack(List<BossAttackSO> allAttacks, CombatMode currentMode, int maxConsecutive)
    {
        List<BossAttackSO> validAttacks = new List<BossAttackSO>();
        float totalWeight = 0f;

        foreach (var attack in allAttacks)
        {
            if (attack.mode != currentMode) continue;
            if (isFirstAttack && attack.isUltimate) continue; // Nunca definitivo primero
            if (attack == lastAttack && consecutiveCount >= maxConsecutive) continue; // Máx 2 seguidos

            validAttacks.Add(attack);
            totalWeight += attack.selectionWeight;
        }

        // Respaldo de seguridad por si la lista queda vacía
        if (validAttacks.Count == 0) return null;

        // Selección ponderada
        float randomValue = Random.Range(0f, totalWeight);
        float cumulative = 0f;
        BossAttackSO chosen = validAttacks[0];

        foreach (var attack in validAttacks)
        {
            cumulative += attack.selectionWeight;
            if (randomValue <= cumulative)
            {
                chosen = attack;
                break;
            }
        }

        // Actualizar historial
        if (chosen == lastAttack)
            consecutiveCount++;
        else
        {
            lastAttack = chosen;
            consecutiveCount = 1;
        }

        isFirstAttack = false;
        return chosen;
    }
}