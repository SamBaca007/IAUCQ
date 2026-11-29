using System.Collections;
using UnityEngine;

public abstract class BossState
{
    protected BossController boss;
    public BossState(BossController boss) { this.boss = boss; }
    public virtual void Enter() { }
    public virtual void Update() { }
    public virtual void Exit() { }
}

// 1. Estado de Selección y Movimiento hacia el jugador
public class BossSelectAttackState : BossState
{
    public BossSelectAttackState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        BossAttackSO nextAttack = boss.Selector.SelectAttack(
            boss.Attacks,
            boss.CurrentMode,
            boss.Config.maxConsecutiveSameAttack
        );

        if (nextAttack != null)
        {
            boss.ChangeState(new BossExecuteAttackState(boss, nextAttack));
        }
    }
}

// 2. Estado de Ejecución (Telegrafiado -> Daño -> Fin). NO se interrumpe por distancia.
public class BossExecuteAttackState : BossState
{
    private BossAttackSO attack;
    private Coroutine attackRoutine;

    public BossExecuteAttackState(BossController boss, BossAttackSO attack) : base(boss)
    {
        this.attack = attack;
    }

    public override void Enter()
    {
        boss.Agent.isStopped = true;
        Debug.Log($"[BOSS] Ejecutando ataque: {attack.attackName} ({attack.mode})");
        attackRoutine = boss.StartCoroutine(RunAttack());
    }

    private IEnumerator RunAttack()
    {
        yield return boss.StartCoroutine(attack.Execute(boss));
        boss.ChangeState(new BossCooldownState(boss));
    }

    public override void Exit()
    {
        if (attackRoutine != null) boss.StopCoroutine(attackRoutine);
        boss.Agent.isStopped = false;
    }
}

// 3. Estado de Cooldown (5 segundos). Aquí usa el NavMeshAgent para navegar obstáculos.
public class BossCooldownState : BossState
{
    private float timer;

    public BossCooldownState(BossController boss) : base(boss) { }

    public override void Enter()
    {
        timer = boss.Config.attackCooldown;
        boss.Agent.isStopped = false;
    }

    public override void Update()
    {
        // Durante el cooldown, el jefe persigue/rodea obstáculos con el NavMeshAgent
        boss.Agent.SetDestination(boss.Player.position);

        // Solo actualizamos el temporizador de cambio de modalidad fuera de un ataque
        boss.UpdateCombatModeTimer();

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            boss.ChangeState(new BossSelectAttackState(boss));
        }
    }
}