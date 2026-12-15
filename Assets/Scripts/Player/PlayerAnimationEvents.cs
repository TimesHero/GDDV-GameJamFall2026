using UnityEngine;
using UnityEngine.Events;

public class PlayerAnimationEvents : MonoBehaviour
{
    [SerializeField] UnityEvent onFootstep = new UnityEvent();

    // Called from Walk.anim at each foot contact.
    public void Footstep() => onFootstep.Invoke();
}
