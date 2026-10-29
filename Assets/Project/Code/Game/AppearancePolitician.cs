using UnityEngine;

public class AppearancePolitician : MonoBehaviour, Appearance
{
    public RuntimeAnimatorController idleController;
    public RuntimeAnimatorController upController;
    public RuntimeAnimatorController downController;
    public RuntimeAnimatorController sideController;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        GoIdle();
    }

    public void TurnRight() => Face(sideController, false);
    public void TurnLeft() => Face(sideController, true);
    public void TurnUp() => Face(upController, false);
    public void TurnDown() => Face(downController, false);
    public void GoIdle() => Face(idleController, false);

    private void Face(RuntimeAnimatorController controller, bool flipX)
    {
        animator.runtimeAnimatorController = controller;
        spriteRenderer.flipX = flipX;
    }
}
