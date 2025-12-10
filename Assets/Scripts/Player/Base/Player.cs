using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    #region Fields
    [Header("Персонажи")]
    private GameObject activeCharacter;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    [Header("Движение")]
    [SerializeField] float speed = 5f;
    private Vector2 movementInput = Vector2.zero;

    [Header("Прыжок")]
    [SerializeField] float thrust = 12f;
    [SerializeField] float maxDoubleJumpHeight = 40f;

    [Header("Приседание")]
    float CROUCH_HEIGHT_MULTIPLIER = 0.5f;

    [Header("Рывок/кувырок")]
    [SerializeField] float rollDistance = 4f;
    [SerializeField] float rollDuration = 0.25f;

    [Header("Здоровье и его UI")]
    [SerializeField] UIScript ui;
    [SerializeField] UnityEngine.UI.Image healthBar;
    [SerializeField] int maxHp = 100;
    [SerializeField] int hp = 100;

    [Header("Прыжок через платформу вниз")]
    [Tooltip("Имя слоя для платформ")]
    [SerializeField] private string platformLayerName = "Platform";
    [Tooltip("Время, в течение которого игрок не будет сталкиваться с платформами при провале")]
    [SerializeField] private float dropThroughDuration = 0.5f;
    [Header("Удар")]
    [Tooltip("Скорость удара задает время на один удар")]
    [SerializeField] private float hittingSpeed = 1f;
    [Tooltip("Дистанция удара")]
    [SerializeField] private float hitDistance = 1f;
    [Tooltip("Урон от удара")]
    [SerializeField] private int hittingDamage = 10;
    [SerializeField] private bool debugMessages = false;
    Rigidbody2D rb;
    private PlayerInput playerInput;
    #endregion
    #region Publlic Properties
    public Rigidbody2D Rb { get { return rb; } }
    public Animator Animator { get => animator; set => animator = value; }
    public SpriteRenderer SR { get => spriteRenderer; set => spriteRenderer = value; }
    public Vector2 MovementInput { get => movementInput; set => movementInput = value; }
    public PlayerInput PlayerInput => playerInput;
    public string PlatformLayerName => platformLayerName;
    public float DropThroughDuration => dropThroughDuration;
    public float Speed => speed;
    public float Thrust => thrust;
    public float MaxDoubleJumpHeight => maxDoubleJumpHeight;
    public float RollDistance => rollDistance;
    public float RollDuration => rollDuration;
    public float CrouchHeightMultiplier => CROUCH_HEIGHT_MULTIPLIER;
    public bool DebugMessages => debugMessages;
    public float GetHittingSpeed()
    {
        return hittingSpeed;
    }

    public float GetHitDistance()
    {

        return hitDistance;
    }
    public int GetHittingDamage()
    {
        return hittingDamage;
    }

    #endregion
    #region Unity MonoBehaviour Callbacks
    void Awake()
    {

        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        UpdateHealthUI();
    }
    void Start()
    {
        playerSM = new StateMachine();
        IdleState = new IdleState(this, playerSM);
        JumpingState = new JumpingState(this, playerSM);
        CrouchingState = new CrouchingState(this, playerSM);
        RollingState = new RollingState(this, playerSM);
        FallingState = new FallingState(this, playerSM);
        HittingState = new HittingState(this, playerSM);
        playerSM.Initialize(IdleState);

    }
    void Update()
    {
        playerSM.CurrentPlayerState.HandleInput();
        playerSM.CurrentPlayerState.LogicUpdate();
    }
    void FixedUpdate()
    {
        playerSM.CurrentPlayerState.PhysicsUpdate();
        animator.SetFloat("Velocity", rb.linearVelocity.y);
    }
    #endregion
    #region Abilities functions

    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp < 0) hp = 0;
        if (debugMessages) Debug.Log("Player took " + damage + " damage. Current HP: " + hp);
        animator.SetTrigger("Hurt");
        UpdateHealthUI();
        if (hp <= 0) Die();
    }

    public void Heal(int amount)
    {
        hp += amount;
        if (hp > maxHp) hp = maxHp;
        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        if (healthBar != null) healthBar.fillAmount = (float)hp / maxHp;
    }

    public void ResetHealth()
    {
        hp = maxHp;
        UpdateHealthUI();
    }

    public void Die()
    {
        ui.GameOver();
    }
    #endregion
    #region State Machine Variables
    public StateMachine playerSM { get; set; }
    public GroundedState GroundedState { get; set; }
    public IdleState IdleState { get; set; }
    public JumpingState JumpingState { get; set; }
    public CrouchingState CrouchingState { get; set; }
    public RollingState RollingState { get; set; }
    public FallingState FallingState { get; set; }
    public HittingState HittingState { get; set; }

    #endregion
}