using UnityEngine;

public class PatrolState : IState
{
    private readonly EnemyAIController aiController;
    public StateTypes Type => StateTypes.Patrol;
    public PatrolState(EnemyAIController aiController)
    {
        this.aiController = aiController;
    }
    public void Enter()
    {
        aiController.MoveToNextPatrolPoint();
    }

    public void Execute()
    {
        if (aiController.CanDetectTarget())
        {
            aiController.TransitionToState(StateTypes.Chase);
            return;
        }

        if (!aiController.Agent.pathPending && aiController.Agent.remainingDistance <= aiController.Agent.stoppingDistance)
        {
            aiController.TransitionToState(StateTypes.Idle);
        }
    }

    public void Exit()
    {
        aiController.StopMoving();
    }
}
