using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroMovement : MonoBehaviour
{
    Animator animator;
    SpriteRenderer renderer;

    [SerializeField]
    public RuntimeAnimatorController idleController;

    [SerializeField]
    public RuntimeAnimatorController upController;

    [SerializeField]
    public RuntimeAnimatorController downController;

    [SerializeField]
    public RuntimeAnimatorController sideController;

    [SerializeField]
    public float speed;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.runtimeAnimatorController = idleController;

        renderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Vector3 tempPos = transform.position;
        bool isMoving = false;

        if (Input.GetKey(KeyCode.RightArrow))
        {
            tempPos.x = tempPos.x + speed;
            animator.runtimeAnimatorController = sideController;
            isMoving = true;
            renderer.flipX = true;
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            tempPos.x = tempPos.x - speed;
            animator.runtimeAnimatorController = sideController;
            isMoving = true;
            renderer.flipX = false;
        }

        if (Input.GetKey(KeyCode.UpArrow))
        {
            tempPos.y = tempPos.y + speed;
            animator.runtimeAnimatorController = upController;
            isMoving = true;
            renderer.flipX = false;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            tempPos.y = tempPos.y - speed;
            animator.runtimeAnimatorController = downController;
            isMoving = true;
            renderer.flipX = false;
        }

        if (!isMoving)
        {
            animator.runtimeAnimatorController = idleController;
            renderer.flipX = false;
        }

        transform.position = tempPos;
    }
}
