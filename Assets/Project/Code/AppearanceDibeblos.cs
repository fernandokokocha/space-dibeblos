using System;
using UnityEngine;

public class AppearanceDibeblos : MonoBehaviour, Appearance
{
    public RuntimeAnimatorController idleController;
    public RuntimeAnimatorController upController;
    public RuntimeAnimatorController downController;
    public RuntimeAnimatorController sideController;
    private Animator animator;
    private SpriteRenderer sr;

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.runtimeAnimatorController = idleController;

        sr = GetComponent<SpriteRenderer>();
    }
    public void TurnRight()
    {
        animator.runtimeAnimatorController = sideController;
        sr.flipX = true;
    }
    public void TurnLeft()
    {
        animator.runtimeAnimatorController = sideController;
        sr.flipX = false;
    }
    public void TurnUp()
    {
        animator.runtimeAnimatorController = upController;
        sr.flipX = false;
    }
    public void TurnDown()
    {
        animator.runtimeAnimatorController = downController;
        sr.flipX = false;
    }

    public void GoIdle()
    {
        animator.runtimeAnimatorController = idleController;
        sr.flipX = false;
    }
}
