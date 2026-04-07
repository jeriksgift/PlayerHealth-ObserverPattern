using UnityEngine;

public class PlayerAnimator : MonoBehaviour, Observer
{
    private Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
        PlayerHealth.instance.subscribe(this);
    }
    public void NotifyHealthUpdate(int health)
    {
        animator.SetTrigger("Hurt");
    }
}