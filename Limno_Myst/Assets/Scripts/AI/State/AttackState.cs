using UnityEngine;

public class AttackState : IState
{
    private readonly EnemyAIController enemyAIController;
    private readonly float attackCooldown;
    private float coolDownTimer;
    public StateTypes Type => StateTypes.Attack;

    public AttackState(EnemyAIController enemyAIController, float attackCooldown = 1.5f)
    {
        this.enemyAIController = enemyAIController;
        this.attackCooldown = attackCooldown;
    }

    public void Enter()
    {
        enemyAIController.StopMoving();
        coolDownTimer = 0f;
        enemyAIController.AnimationController.TryHitPlayer();
    }

    public void Execute()
    {
        if (!enemyAIController.CanSeeTarget())
        {
            enemyAIController.TransitionToState(StateTypes.Patrol);
            return;
        }

        Vector3 directionToPlayer = (enemyAIController.Player.position - enemyAIController.transform.position).normalized;
        directionToPlayer.y = 0;
        if (directionToPlayer.sqrMagnitude > 0.001f)
        {
            enemyAIController.transform.rotation = Quaternion.Slerp(enemyAIController.transform.rotation, Quaternion.LookRotation(directionToPlayer), Time.deltaTime * 10f);
        }

        float distance = Vector3.Distance(enemyAIController.transform.position, enemyAIController.Player.position);
        if (distance > enemyAIController.AttackRange * 1.5f)
        {
            enemyAIController.TransitionToState(StateTypes.Chase);
            return;
        }
        coolDownTimer += Time.deltaTime;
        if (coolDownTimer >= attackCooldown)
        {
            coolDownTimer = 0f;
            PerformAttack();
        }
    }

    public void Exit()
    {
    }

    private void PerformAttack()
    {
        enemyAIController.AnimationController.PlayAttack();
        enemyAIController.AnimationController.TryHitPlayer();
    }
}
