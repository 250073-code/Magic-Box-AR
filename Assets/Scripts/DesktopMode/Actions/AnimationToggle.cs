using UnityEngine;

/// <summary>Monika: запускает анимацию и ставит на паузу.</summary>
public class AnimationToggle : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private bool playing;

    private void Start() => animator.speed = 0f;

    public void Toggle()
    {
        playing = !playing;
        animator.speed = playing ? 1f : 0f;
    }
}
