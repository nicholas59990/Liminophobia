using UnityEngine;

public abstract class BaseAIAnimationController : MonoBehaviour
{
    [SerializeField] protected Animator animator;

    protected virtual void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    protected void PlayState(string stateName, string fallbackStateName)
    {
        if (animator == null)
        {
            return;
        }

        int stateHash = Animator.StringToHash(stateName);
        if (animator.HasState(0, stateHash))
        {
            animator.CrossFadeInFixedTime(stateHash, 0.1f);
            return;
        }

        int fallbackHash = Animator.StringToHash(fallbackStateName);
        if (animator.HasState(0, fallbackHash))
        {
            animator.CrossFadeInFixedTime(fallbackHash, 0.1f);
        }
    }
}
