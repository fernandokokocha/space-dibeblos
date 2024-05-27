using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Grid grid;
    public GameManager gameManager;
    public GameSetup gameSetup;
    public GameObject druidPrefab;
    public GameObject dibeblosPrefab;
    public GameObject normalWeaponPrefab;
    public GameObject druidWeaponPrefab;

    private Appearance appearance;
    private Stats stats;
    private Rigidbody2D rb;
    private Vector3Int cell = new Vector3Int(100, 100, 100);
    private bool autoAttack = false;
    private bool paused = false;

    public event Action<bool> OnAutoAttackToggle;
    public event Action<int, int> OnTileChange;

    void Start()
    {
        SetupClass();

        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        gameManager.OnTogglePause += TogglePaused;
        paused = gameManager.paused;
    }

    private void SetupClass()
    {
        stats = GetComponent<Stats>();
        stats.Setup(gameSetup);
        transform.GetChild(0).GetComponent<Health>().SetMaxHP(stats.baseHP);

        GameObject prefab = gameSetup.klass == "Dibeblos" ? dibeblosPrefab : druidPrefab;
        GameObject dibeblos = Instantiate(prefab, new Vector3(0, 0, 0), Quaternion.identity, gameObject.transform);
        appearance = dibeblos.GetComponent<Appearance>();

        GameObject weaponPrefab = gameSetup.klass == "Dibeblos" ? normalWeaponPrefab : druidWeaponPrefab;
        GameObject weapon = Instantiate(weaponPrefab, new Vector3(0, 0, 0), Quaternion.identity, gameObject.transform);
        weapon.GetComponent<Weapon>().Setup(transform, gameManager);
    }

    void Update()
    {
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

        if (!isMoving)
        {
            appearance.GoIdle();
            return;
        }
        if (isMovingRight)
        {
            appearance.TurnRight();
            return;
        }
        if (isMovingLeft)
        {
            appearance.TurnLeft();
            return;
        }
        if (isMovingUp)
        {
            appearance.TurnUp();
            return;
        }
        if (isMovingDown)
        {
            appearance.TurnDown();
            return;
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
            OnTileChange?.Invoke(cell.x, cell.y);
        }
    }

    private void TogglePaused(bool newValue)
    {
        paused = newValue;
    }
}
