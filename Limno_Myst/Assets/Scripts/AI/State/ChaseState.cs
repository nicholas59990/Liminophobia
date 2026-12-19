using UnityEngine;

public class ChaseState : IState
{
    private readonly EnemyAIController aiController;
    public StateTypes Type => StateTypes.Chase;

    public ChaseState(EnemyAIController aiController)
    {
        this.aiController = aiController;
    }

    public void Enter()
    {
        aiController.MoveToPlayer();
    }

    public void Execute()
    {
        if (!aiController.CanDetectTarget())
        {
            aiController.TransitionToState(StateTypes.Patrol);
            return;
        }

        float distanceToPlayer = Vector3.Distance(aiController.transform.position, aiController.Player.position);
        if (distanceToPlayer <= aiController.AttackRange)
        {
            aiController.TransitionToState(StateTypes.Attack);
            return;
        }

        aiController.MoveToPlayer();
    }

    public void Exit()
    {
        aiController.StopMoving();
    }
}
