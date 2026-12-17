using UnityEngine;

[System.Serializable]
public struct AIAnimationStateMapping
{
    [Tooltip("AI state that triggers this animation.")]
    public StateTypes state;

    [Tooltip("Full Animator state path, for example: Base Layer.rig|Idle.")]
    public string animatorStatePath;
}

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

    protected bool PlayState(string statePath)
    {
        if (animator == null)
        {
            Debug.LogError("Cannot play an AI animation because no Animator is assigned or found.", this);
            return false;
        }

        int stateHash = Animator.StringToHash(statePath);
        if (animator.HasState(0, stateHash))
        {
            animator.CrossFadeInFixedTime(stateHash, 0.1f);
            return true;
        }

        return false;
    }
}
