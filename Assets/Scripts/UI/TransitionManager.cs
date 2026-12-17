using UnityEngine;

public class TransitionManager : MonoBehaviour
{
    [SerializeField] Animator transitionAnimator;

    void OnEnable()
    {
        Events.OnPlayerDied += DeathTransition;
    }

    void OnDisable()
    {
        Events.OnPlayerDied -= DeathTransition;
    }

    private void DeathTransition()
    {
        transitionAnimator.SetTrigger("Transition");
    }
}
