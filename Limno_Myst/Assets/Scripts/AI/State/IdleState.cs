using UnityEngine;

public class IdleState : IState
{
    private readonly EnemyAIController aiController;
    private readonly float idleDuration;
    private float idleTimer;
    public StateTypes Type => StateTypes.Idle;

    public IdleState(EnemyAIController aiController, float idleDuration = 2f)
    {
        this.aiController = aiController;
        this.idleDuration = idleDuration;
    }

    public void Enter()
    {
        idleTimer = 0f;
        aiController.StopMoving();
    }

    public void Execute()
    {
        if (aiController.CanDetectTarget())
        {
            aiController.TransitionToState(StateTypes.Chase);
            return;
        }

        idleTimer += Time.deltaTime;
        if (idleTimer >= idleDuration)
        {
            aiController.TransitionToState(StateTypes.Patrol);
        }
    }

    public void Exit()
    {

    }
}
