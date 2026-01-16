using StarterAssets;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{

    public float CurrentHealth;
    public float MaxHealth;
    Ragdol ragdol;
    Animator animator;
   public AudioSource PlayerHurtSound;
    PlayerInput playerInput;
    CharacterController characterController;
    public bool isDead;



    void Start()
    {
        isDead = false;
        characterController = GetComponent<CharacterController>();
        CurrentHealth = MaxHealth;
        playerInput = GetComponent<PlayerInput>();
        ragdol = GetComponent<Ragdol>();
        animator = GetComponent<Animator>();
        var rigidbodies = GetComponentsInChildren<Rigidbody>();
        foreach (var rb in rigidbodies)
        {
            HitBoxScript hitbox = rb.gameObject.AddComponent<HitBoxScript>();
            hitbox.playerHealth = this;
        }

    }

    public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;
      
        if (CurrentHealth <= 0)
        {
            Die();
            animator.enabled = false;
            playerInput.enabled = false;
            characterController.enabled = false;
            return;
        }
        else {
            PlayerHurtSound.PlayOneShot(PlayerHurtSound.clip);
        }
    }

    public void Die()
    {
        isDead = true;
        Debug.Log("Player is Dead true");
        if (ragdol != null)
        {
            ragdol.EnableRagdoll();
            Debug.Log("Ragdoll command sent!");

        }
        


    }
    void Update()
    {

    }
}
