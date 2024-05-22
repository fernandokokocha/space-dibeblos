using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public RuntimeAnimatorController idleController;
    public RuntimeAnimatorController upController;
    public RuntimeAnimatorController downController;
    public RuntimeAnimatorController sideController;
    public float speed;
    public TilesManager tilesManager;
    public Grid grid;
    public GameManager gameManager;
    public StatsPanel statsPanel;
    private Stats stats;

    private Animator animator;
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Vector3Int cell = new Vector3Int(100, 100, 100);
    private bool autoAttack = false;
    private bool paused = false;
    private bool showStats = false;

    public event Action<bool> OnAutoAttackToggle;

    void Start()
    {
        stats = GetComponent<Stats>();

        animator = GetComponent<Animator>();
        animator.runtimeAnimatorController = idleController;

        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        sr = GetComponent<SpriteRenderer>();

        gameManager.OnTogglePause += TogglePaused;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleShowStats();
        }

        if (paused) return;
        if (Input.GetKeyDown(KeyCode.Q))
        {
            autoAttack = !autoAttack;
            OnAutoAttackToggle?.Invoke(autoAttack);
        }
        UpdateAnimation();
        UpdateMovement();
        UpdateTileData();
    }

    private void UpdateAnimation()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        bool isMovingLeft = x < 0.0f;
        bool isMovingRight = x > 0.0f;
        bool isMovingUp = y > 0.0f;
        bool isMovingDown = y < 0.0f;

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
        rb.transform.Translate(movement * stats.movementSpeed * Time.deltaTime);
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

    private void TogglePaused(bool newValue)
    {
        paused = newValue;
    }
    private void ToggleShowStats()
    {
        showStats = !showStats;

        if (showStats)
        {
            gameManager.PauseGame();
            statsPanel.Show(stats);
        }
        else
        {
            statsPanel.Hide();
            gameManager.ResumeGame();
        }

    }
}
