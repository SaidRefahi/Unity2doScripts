using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(StatusEffectManager))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    private Rigidbody rb;
    private Vector2 moveInput;

    [Header("Abilities")]
    [SerializeField] private AbilitySO meleeAbility;
    [SerializeField] private AbilitySO rangedAbility;
    [SerializeField] private AbilitySO invisibilityAbility;

    [Header("Aim")]
    [SerializeField] private Transform aimPoint;
    
    [Header("Animation")]
    [Tooltip("Arrastra aquí el componente Animator de tu personaje.")]
    [SerializeField] private Animator animator;

    // Hashes de parámetros para optimización (más rápido que usar strings)
    private readonly int moveSpeedHash = Animator.StringToHash("moveSpeed");
    private readonly int attackMeleeHash = Animator.StringToHash("attackMelee");
    private readonly int attackRangedHash = Animator.StringToHash("attackRanged");
    private readonly int useAbilityHash = Animator.StringToHash("useAbility");

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        // Actualizamos el Animator en Update para que sea más responsivo.
        // moveInput.magnitude será 0 si está quieto y > 0 si se mueve.
        if (animator != null)
        {
            animator.SetFloat(moveSpeedHash, moveInput.magnitude);
        }
    }

    private void FixedUpdate()
    {
        // Movemos el Rigidbody en FixedUpdate por físicas estables.
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y);
        
        if (move.sqrMagnitude > 0.0001f)
        {
            rb.MovePosition(rb.position + move * moveSpeed * Time.fixedDeltaTime);
            Quaternion targetRot = Quaternion.LookRotation(move.normalized, Vector3.up);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime));
        }
    }

    // --- MÉTODOS DE INPUT ---

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
    
    public void OnMeleeAttack(InputValue value)
    {
        if (value.isPressed)
        {
            UseAbility(meleeAbility);
            if (animator != null) animator.SetTrigger(attackMeleeHash);
        }
    }

    public void OnRangedAttack(InputValue value)
    {
        if (value.isPressed)
        {
            UseAbility(rangedAbility);
            if (animator != null) animator.SetTrigger(attackRangedHash);
        }
    }

    public void OnInvisibility(InputValue value)
    {
        if (value.isPressed)
        {
            UseAbility(invisibilityAbility);
            if (animator != null) animator.SetTrigger(useAbilityHash);
        }
    }
    
    // --- LÓGICA DE HABILIDADES ---
    private void UseAbility(AbilitySO ability)
    {
        if (ability == null) return;
        if (ability is IAimable aimableAbility)
        {
            aimableAbility.aimSource = aimPoint;
        }
        ability.Execute(gameObject);
    }
    
    // --- API DE EVOLUCIÓN ---
    public void EvolveAbility(AbilitySlot slot, AbilitySO newAbility)
    {
        switch (slot)
        {
            case AbilitySlot.Melee:
                meleeAbility = newAbility;
                break;
            case AbilitySlot.Ranged:
                rangedAbility = newAbility;
                break;
            case AbilitySlot.Invisibility:
                invisibilityAbility = newAbility;
                break;
        }
    }
}