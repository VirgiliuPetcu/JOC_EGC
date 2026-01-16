using System.Diagnostics.Contracts;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;


public class Ragdol : MonoBehaviour
{
    Rigidbody[] rigidbodies;
    Animator animator;
    NavMeshAgent agent;
    public CharacterController characterController;
    CapsuleCollider [] capsuleColliders;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbodies = GetComponentsInChildren<Rigidbody>();
       
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        characterController = GetComponent<CharacterController>();
        capsuleColliders = GetComponentsInChildren<CapsuleCollider>();
        DisableRagdoll();
    }


    public void EnableRagdoll() {
        foreach (var rigidBody in rigidbodies)
        {
            rigidBody.isKinematic = false;
        
        }
        foreach (var collider in capsuleColliders) {
            collider.excludeLayers = 0;
            collider.excludeLayers = LayerMask.GetMask("Player");
        }
       
   
        animator.enabled = false; // Turn it off HARD
        agent.enabled = false;
        characterController.enabled = false;
    }

    public void DisableRagdoll() {
        foreach (var rigidBody in rigidbodies)
        {
            rigidBody.isKinematic = true;
           
        }
        foreach (var collider in capsuleColliders)
        {
            collider.excludeLayers = 0;
        }

        animator.enabled = true;
        agent.enabled = true;
        characterController.enabled = true;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
