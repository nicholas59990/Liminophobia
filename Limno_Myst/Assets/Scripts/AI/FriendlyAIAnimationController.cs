using UnityEngine;

public class FriendlyAIAnimationController : BaseAIAnimationController
{
    public void PlayDialogue(bool isTalking)
    {
        animator?.SetBool("IsTalking", isTalking);
    }
}
