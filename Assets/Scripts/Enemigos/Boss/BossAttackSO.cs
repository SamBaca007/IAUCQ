using System.Collections;
using UnityEngine;

public abstract class BossAttackSO : ScriptableObject
{
    public string attackName;
    public CombatMode mode;

    [Header("Reglas del Seleccionador")]
    [Min(1)] public float selectionWeight = 10f; // Ponle ej. 2 o 3 a los Definitivos
    public bool isUltimate = false;

    [Header("Tiempos y Telegrafiado")]
    public float telegraphDuration = 1.2f; // Tiempo de aviso visual
    public float executionDuration = 0.8f; // Duración del golpe/habilidad
    public float damage = 15f;
    public float rangeOrRadius = 4f;

    [Header("Feedback (VFX / Indicadores)")]
    public GameObject telegraphPrefab; // Ej. círculo rojo en el suelo o línea de dash
    public GameObject attackVfxPrefab;

    [Header("Audio")]
    public AudioClip telegraphSFX;
    public AudioClip attackSFX;

    // Cada ataque define su propia lógica aquí
    public abstract IEnumerator Execute(BossController boss);
}