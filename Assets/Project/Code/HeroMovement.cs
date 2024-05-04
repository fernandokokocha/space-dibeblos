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

    [SerializeField]
    Grid grid;

    private Vector3Int cell = new Vector3Int(100, 100, 100);

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.runtimeAnimatorController = idleController;

        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        UpdateAnimation();
        UpdateMovement();
        UpdateTileData();
    }

    private void UpdateAnimation()
    {
        bool isMovingLeft = Input.GetKey(KeyCode.LeftArrow);
        bool isMovingRight = Input.GetKey(KeyCode.RightArrow);
        bool isMovingUp = Input.GetKey(KeyCode.UpArrow);
        bool isMovingDown = Input.GetKey(KeyCode.DownArrow);

        bool isMovingHorizontally = isMovingLeft | isMovingRight;
        bool isMovingVertically = isMovingUp | isMovingDown;
        bool isMoving = isMovingHorizontally | isMovingVertically;

        if (isMovingRight)
        {
            animator.runtimeAnimatorController = sideController;
            sr.flipX = true;
        }
        else if (isMovingLeft)
        {
            animator.runtimeAnimatorController = sideController;
            sr.flipX = false;
        }

        if (isMovingUp)
        {
            if (!isMovingHorizontally)
            {
                animator.runtimeAnimatorController = upController;
                sr.flipX = false;
            }
        }
        else if (isMovingDown)
        {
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
    }

    private void UpdateMovement()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(x, y, 0);
        transform.Translate(movement * speed * Time.deltaTime);
    }

    private void UpdateTileData()
    {
        Vector3Int nextCell = grid.LocalToCell(transform.position);
        if (nextCell != cell)
        {
            cell = nextCell;
            tilesManager.EnsureTiles(cell);
        }
    }
}
