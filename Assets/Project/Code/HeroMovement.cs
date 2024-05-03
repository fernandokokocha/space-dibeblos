using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroMovement : MonoBehaviour
{
    Animator animator;
    SpriteRenderer sr;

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

    [SerializeField]
    public TilesManager tilesManager;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.runtimeAnimatorController = idleController;

        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Vector3 tempPos = transform.position;

        bool isMovingLeft = Input.GetKey(KeyCode.LeftArrow);
        bool isMovingRight = Input.GetKey(KeyCode.RightArrow);
        bool isMovingUp = Input.GetKey(KeyCode.UpArrow);
        bool isMovingDown = Input.GetKey(KeyCode.DownArrow);

        bool isMovingHorizontally = isMovingLeft | isMovingRight;
        bool isMovingVertically = isMovingUp | isMovingDown;
        bool isMoving = isMovingHorizontally | isMovingVertically;

        if (isMovingRight)
        {
            tempPos.x = tempPos.x + speed;
            animator.runtimeAnimatorController = sideController;
            sr.flipX = true;
        }
        else if (isMovingLeft)
        {
            tempPos.x = tempPos.x - speed;
            animator.runtimeAnimatorController = sideController;
            sr.flipX = false;
        }

        if (isMovingUp)
        {
            tempPos.y = tempPos.y + speed;
            if (!isMovingHorizontally)
            {
                animator.runtimeAnimatorController = upController;
                sr.flipX = false;
            }
        }
        else if (isMovingDown)
        {
            tempPos.y = tempPos.y - speed;
            if (!isMovingHorizontally)
            {
                animator.runtimeAnimatorController = downController;
                sr.flipX = false;
            }
        }

        if (!isMoving)
        {
            animator.runtimeAnimatorController = idleController;
            sr.flipX = false;
        }

        transform.position = tempPos;

        GenerateNewTiles();
    }

    private void GenerateNewTiles()
    {
        Vector3 topLeft = GetComponent<Renderer>().bounds.min;
        Vector3 bottomRight = GetComponent<Renderer>().bounds.max;

        tilesManager.GenerateIfNotExistsFromLocal(new Vector3(topLeft.x, topLeft.y, 0.0f));
        tilesManager.GenerateIfNotExistsFromLocal(new Vector3(topLeft.x, bottomRight.y, 0.0f));
        tilesManager.GenerateIfNotExistsFromLocal(new Vector3(bottomRight.x, bottomRight.y, 0.0f));
        tilesManager.GenerateIfNotExistsFromLocal(new Vector3(bottomRight.x, topLeft.y, 0.0f));

        Vector3 center = GetComponent<Renderer>().bounds.center;
        tilesManager.GenerateIfNotExistsFromLocal(center);
    }
}
