using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class BossController : MonoBehaviour
{
    [Header("Configuración (ScriptableObjects)")]
    public BossConfigSO Config;
    public List<BossAttackSO> Attacks;

    [Header("Referencias")]
    public Transform Player;

    [Header("Combate")]
    public Transform FirePoint; // Punto desde donde salen balas y láser
    public LayerMask PlayerLayer;

    [Header("Salud y UI")]
    public int maxHp = 350;
    private int currentHp;
    public Slider barraDeVidaJefe;
    public TMP_Text textoHPJefe;
    public AudioClip hurtSFX;

    [Header("Animación")]
    public Animator mechAnimator;

    public NavMeshAgent Agent { get; private set; }
    public BossAttackSelector Selector { get; private set; }
    public CombatMode CurrentMode { get; private set; }

    private BossState currentState;
    private float outOfRangeTimer = 0f;
    private Vector3 lastPosition;

    public float initialDelay = 2.5f; // Segundos antes del primer ataque

    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        Selector = new BossAttackSelector();
    }

    private void Start()
    {
        // Evaluación inicial de distancia
        float dist = Vector3.Distance(transform.position, Player.position);
        CurrentMode = dist <= Config.meleeRange ? CombatMode.Melee : CombatMode.Ranged;

        // Inicia directo en el seleccionador (o en Cooldown si quieres darle respiro al jugador)
        StartCoroutine(StartBattleDelay());
        currentHp = maxHp;

        if (barraDeVidaJefe != null)
        {
            barraDeVidaJefe.maxValue = maxHp;
        }
        ActualizarUI();

        lastPosition = transform.position;
    }

    private System.Collections.IEnumerator StartBattleDelay()
    {
        LookAtPlayer();
        yield return new WaitForSeconds(initialDelay);
        ChangeState(new BossSelectAttackState(this));
    }

    private void Update()
    {
        currentState?.Update();
    }

    private void LateUpdate()
    {
        if (mechAnimator != null)
        {
            float frameSpeed = (transform.position - lastPosition).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
            float agentSpeed = (Agent != null && Agent.enabled) ? Agent.velocity.magnitude : 0f;
            float finalSpeed = Mathf.Max(frameSpeed, agentSpeed);

            mechAnimator.SetFloat("Speed", finalSpeed);
        }
        lastPosition = transform.position;
    }

    public void ChangeState(BossState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }

    // Regla de los 4 segundos completos antes de cambiar entre Melee y Ranged
    public void UpdateCombatModeTimer()
    {
        float dist = Vector3.Distance(transform.position, Player.position);
        CombatMode desiredMode = dist <= Config.meleeRange ? CombatMode.Melee : CombatMode.Ranged;

        if (desiredMode != CurrentMode)
        {
            outOfRangeTimer += Time.deltaTime;
            if (outOfRangeTimer >= Config.modeSwitchDelay)
            {
                CurrentMode = desiredMode;
                outOfRangeTimer = 0f;
                Debug.Log($"[BOSS] Cambió de modalidad a: {CurrentMode}");
            }
        }
        else
        {
            // Si el jugador vuelve al rango original antes de los 4s, se reinicia el contador
            outOfRangeTimer = 0f;
        }
    }

    public void LookAtPlayer()
    {
        Vector3 dir = (Player.position - transform.position).normalized;
        dir.y = 0;
        if (dir != Vector3.zero) transform.rotation = Quaternion.LookRotation(dir);

        // Inclina el FirePoint hacia el torso del jugador
        if (FirePoint != null)
        {
            Vector3 targetCenter = Player.position - Vector3.up * 0.2f;
            FirePoint.LookAt(targetCenter);
        }
    }

    public void PerformAttackAction(BossAttackSO attack)
    {
        Debug.Log($"[BOSS] ¡Ejecuta {attack.attackName} por {attack.damage} de daño!");
        if (attack.attackVfxPrefab != null)
        {
            Instantiate(attack.attackVfxPrefab, transform.position, transform.rotation);
        }
        // Aquí conectarás el daño real (OverlapSphere para Melee/AoE, proyectil para Ranged, etc.)
    }

    public void DamagePlayer(float damage) // Si en tu script ya dice 'int damage', déjalo como int
    {
        if (Player == null) return;

        PlayerController playerCtrl = Player.GetComponent<PlayerController>();
        if (playerCtrl != null)
        {
            playerCtrl.TakeDamage(Mathf.RoundToInt(damage));
        }
    }

    public void ApplyKnockbackToPlayer(Vector3 direction, float force, float duration)
    {
        if (Player == null) return;

        PlayerController playerCtrl = Player.GetComponent<PlayerController>();
        if (playerCtrl != null)
        {
            playerCtrl.ApplyKnockback(direction, force, duration);
        }
    }

    public void TakeDamage(int cantidad)
    {
        if (currentHp <= 0) return;

        currentHp = Mathf.Max(0, currentHp - cantidad);
        AudioManager.Instance?.PlaySFX(hurtSFX, 0.7f);
        ActualizarUI();

        if (currentHp <= 0)
        {
            Morir();
        }
    }

    void ActualizarUI()
    {
        if (barraDeVidaJefe != null)
            barraDeVidaJefe.value = currentHp;

        if (textoHPJefe != null)
            textoHPJefe.text = $"{currentHp} / {maxHp}";
    }

    void Morir()
    {
        Debug.Log("[BOSS] ¡El jefe ha sido derrotado!");
        StopAllCoroutines();
        if (barraDeVidaJefe != null) barraDeVidaJefe.gameObject.SetActive(false);

        PlayAnimationTrigger("Die");
        GetComponent<Collider>().enabled = false;
        Agent.enabled = false;

        GameFlowManager.Instance?.TriggerVictory();
    }

    public void PlayAnimationTrigger(string triggerName)
    {
        if (mechAnimator != null)
        {
            mechAnimator.SetTrigger(triggerName);
        }
    }
}