using UnityEngine;
using System.Collections.Generic;

public class EnemyAIAnimationController : BaseAIAnimationController
{
    [SerializeField] private List<AIAnimationStateMapping> animationStateMappings = new List<AIAnimationStateMapping>();
    [SerializeField, Min(0f)] private float attackHitDelay = 1f;
    private readonly HashSet<StateTypes> reportedMissingMappings = new HashSet<StateTypes>();
    private readonly HashSet<StateTypes> reportedInvalidMappings = new HashSet<StateTypes>();
    private AudioSource stateSoundSource;
    private AudioClip idleSound;
    private AudioClip chaseSound;
    private StateTypes currentAIState;
    private bool hasAIState;
    private bool canPlayIdleSound;
    private bool canPlayChaseSound;
    private float idleSoundMinInterval;
    private float idleSoundMaxInterval;
    private float nextIdleSoundTime;
    private float chaseSoundMinInterval;
    private float chaseSoundMaxInterval;
    private float nextChaseSoundTime;

    private void Update()
    {
        if (stateSoundSource == null || stateSoundSource.isPlaying)
        {
            return;
        }

        if (canPlayChaseSound && chaseSound != null && Time.time >= nextChaseSoundTime)
        {
            PlayStateSound(chaseSound, chaseSoundMinInterval, chaseSoundMaxInterval, ref nextChaseSoundTime);
        }
        else if (canPlayIdleSound && idleSound != null && Time.time >= nextIdleSoundTime)
        {
            PlayStateSound(idleSound, idleSoundMinInterval, idleSoundMaxInterval, ref nextIdleSoundTime);
        }
    }

    public void ConfigureStateSounds(
        AudioClip idleClip,
        AudioClip chaseClip,
        float minInterval,
        float maxInterval)
    {
        idleSound = idleClip;
        chaseSound = chaseClip;
        idleSoundMinInterval = Mathf.Max(1f, minInterval);
        idleSoundMaxInterval = Mathf.Max(idleSoundMinInterval, maxInterval);
        chaseSoundMinInterval = idleSoundMinInterval;
        chaseSoundMaxInterval = idleSoundMaxInterval;

        if (idleSound == null && chaseSound == null)
        {
            return;
        }

        stateSoundSource = GetComponent<AudioSource>();
        if (stateSoundSource == null)
        {
            stateSoundSource = gameObject.AddComponent<AudioSource>();
        }

        stateSoundSource.playOnAwake = false;
        stateSoundSource.loop = false;
        stateSoundSource.spatialBlend = 1f;
        stateSoundSource.dopplerLevel = 0f;
        stateSoundSource.minDistance = 2.5f;
        stateSoundSource.maxDistance = 20f;

        if (canPlayIdleSound && idleSound != null)
        {
            ScheduleNextIdleSound();
        }
    }

    public void SetAIState(StateTypes state)
    {
        bool wasIdleOrPatrol = hasAIState &&
            (currentAIState == StateTypes.Idle || currentAIState == StateTypes.Patrol);
        bool wasChasingOrAttacking = hasAIState &&
            (currentAIState == StateTypes.Chase || currentAIState == StateTypes.Attack);
        currentAIState = state;
        hasAIState = true;

        canPlayIdleSound = state == StateTypes.Idle || state == StateTypes.Patrol;
        canPlayChaseSound = state == StateTypes.Chase || state == StateTypes.Attack;
        if (stateSoundSource != null)
        {
            bool isIdleOrPatrol = canPlayIdleSound;
            bool isChasingOrAttacking = canPlayChaseSound;
            if ((wasIdleOrPatrol && isChasingOrAttacking) ||
                (wasChasingOrAttacking && isIdleOrPatrol))
            {
                stateSoundSource.Stop();
            }
        }

        if (canPlayIdleSound && !wasIdleOrPatrol)
        {
            ScheduleNextIdleSound();
        }
        else if (canPlayChaseSound && !wasChasingOrAttacking && chaseSound != null)
        {
            PlayStateSound(chaseSound, chaseSoundMinInterval, chaseSoundMaxInterval, ref nextChaseSoundTime);
        }

        switch (state)
        {
            case StateTypes.Idle:
            case StateTypes.Patrol:
            case StateTypes.Chase:
                PlayMappedState(state);
                break;
            case StateTypes.Attack:
                PlayAttack();
                break;
        }
    }

    public void ConfigureAnimationStates(IList<AIAnimationStateMapping> mappings)
    {
        animationStateMappings = mappings == null
            ? new List<AIAnimationStateMapping>()
            : new List<AIAnimationStateMapping>(mappings);
        reportedMissingMappings.Clear();
        reportedInvalidMappings.Clear();
    }

    private void PlayMappedState(StateTypes state)
    {
        for (int i = 0; i < animationStateMappings.Count; i++)
        {
            AIAnimationStateMapping mapping = animationStateMappings[i];
            if (mapping.state != state)
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(mapping.animatorStatePath) || !PlayState(mapping.animatorStatePath))
            {
                if (reportedInvalidMappings.Add(state))
                {
                    Debug.LogWarning(
                        "No valid Animator state path is configured for AI state " + state + ".",
                        this);
                }
            }

            return;
        }

        if (reportedMissingMappings.Add(state))
        {
            Debug.LogWarning("No Animator state mapping is configured for AI state " + state + ".", this);
        }
    }

    private void ScheduleNextIdleSound()
    {
        nextIdleSoundTime = Time.time + Random.Range(idleSoundMinInterval, idleSoundMaxInterval);
    }

    private void PlayStateSound(AudioClip clip, float minInterval, float maxInterval, ref float nextPlayTime)
    {
        stateSoundSource.clip = clip;
        stateSoundSource.Play();
        nextPlayTime = Time.time + clip.length + Random.Range(minInterval, maxInterval);
    }

    public void PlayAttack()
    {
        PlayMappedState(StateTypes.Attack);
        CancelInvoke(nameof(TryHitPlayer));
        Invoke(nameof(TryHitPlayer), attackHitDelay);
    }

    public void TryHitPlayer()
    {
        EnemyAIController enemyAIController = GetComponentInParent<EnemyAIController>();
        if (enemyAIController == null || !enemyAIController.CanDetectTarget())
        {
            return;
        }

        if (!enemyAIController.CheckHandsCollision(out _, "Player", enemyAIController.AttackRange))
        {
            return;
        }

        GenManager genManager = FindAnyObjectByType<GenManager>();
        if (genManager == null)
        {
            Debug.LogError("Cannot respawn the player because GenManager is missing.", this);
            return;
        }

        SceneLoader sceneLoader = FindFirstObjectByType<SceneLoader>();

        if (sceneLoader != null)
        {

            // Resets the flashlight battery when an enemy kills the player
            FlashlightToggle flashlight = FindFirstObjectByType<FlashlightToggle>();

            if (flashlight != null)
            {
                flashlight.ResetBattery();
            }

            sceneLoader.LoadScene("EndScene");
        }
        // genManager.RespawnPlayer();
    }

    public void PauseEnemySound(bool pause)
    {
        if (stateSoundSource != null)
        {
            if (pause)
            {
                stateSoundSource.Pause();
            }
            else
            {
                stateSoundSource.UnPause();
            }
        }
    }
}
