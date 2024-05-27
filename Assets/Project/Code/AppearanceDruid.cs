using System;
using UnityEngine;

public class AppearanceDruid: MonoBehaviour, Appearance
{
    public RuntimeAnimatorController idleController;
    public RuntimeAnimatorController walkController;
    private Animator animator;
    private SpriteRenderer sr;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.runtimeAnimatorController = idleController;

        sr = GetComponent<SpriteRenderer>();
    }
    public void TurnRight()
    {
        animator.runtimeAnimatorController = walkController;
        sr.flipX = false;
    }
    public void TurnLeft()
    {
        animator.runtimeAnimatorController = walkController;
        sr.flipX = true;
    }
    public void TurnUp()
    {
        animator.runtimeAnimatorController = walkController;
        sr.flipX = false;
    }
    public void TurnDown()
    {
        animator.runtimeAnimatorController = walkController;
        sr.flipX = false;
    }

    public void GoIdle()
    {
        animator.runtimeAnimatorController = idleController;
        sr.flipX = false;
    }
}
