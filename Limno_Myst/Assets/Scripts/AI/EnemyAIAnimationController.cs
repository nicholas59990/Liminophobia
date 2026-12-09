using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyAIAnimationController : BaseAIAnimationController
{
    [SerializeField] private string idleAnimationState = "Base Layer.BoneWalker_Rig|Idle";
    [SerializeField] private string patrolAnimationState = "Base Layer.BoneWalker_Rig|Walk";
    [SerializeField] private string chaseAnimationState = "Base Layer.BoneWalker_Rig|Run";
    [SerializeField] private string attackAnimationState = "Base Layer.BoneWalker_Rig|Attack";
    [SerializeField] private string fallbackAnimationState = "Base Layer.Idle";
    private EnemyAIController enemyAIController;

    protected override void Awake()
    {
        base.Awake();
        enemyAIController = GetComponentInParent<EnemyAIController>();
    }

    public void SetAIState(StateTypes state)
    {
        switch (state)
        {
            case StateTypes.Idle:
                PlayState(idleAnimationState, fallbackAnimationState);
                break;
            case StateTypes.Patrol:
                PlayState(patrolAnimationState, fallbackAnimationState);
                break;
            case StateTypes.Chase:
                PlayState(chaseAnimationState, fallbackAnimationState);
                break;
            case StateTypes.Attack:
                PlayAttack();
                break;
        }
    }

    public void PlayAttack()
    {
        PlayState(attackAnimationState, fallbackAnimationState);
    }

    public void TryHitPlayer()
    {
        if (enemyAIController != null &&
            enemyAIController.CheckHandsCollision(out _, "Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
