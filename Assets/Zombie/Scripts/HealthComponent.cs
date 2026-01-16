using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class HealthComponent : MonoBehaviour
{


    public float CurrentHealth;
    public float MaxHealth;
    Ragdol ragdol;

    List<AudioSource> ZombieDeathSounds;
    public AudioSource ZombieDeathSound1;
    public AudioSource ZombieDeathSound2;
    public AudioSource ZombieDeathSound3;
    public AudioSource ZombieDeathSound4;
    public bool isDead = false;


    void Start()
    {
     CurrentHealth = MaxHealth;
        ragdol = GetComponent<Ragdol>();
        ZombieDeathSounds = new List<AudioSource>();
        ZombieDeathSounds.Add(ZombieDeathSound1);
        ZombieDeathSounds.Add(ZombieDeathSound2);
        ZombieDeathSounds.Add(ZombieDeathSound3);
        ZombieDeathSounds.Add(ZombieDeathSound4);



        var rigidbodies = GetComponentsInChildren<Rigidbody>();
        foreach (var rb in rigidbodies)
        {
            HitBoxScript hitbox = rb.gameObject.AddComponent<HitBoxScript>();
            hitbox.healthComponent = this;
        }

    }

    public void TakeDamage(float damage) { 
        CurrentHealth -= damage;
        
        if (CurrentHealth <= 0) {
            Die();
            
        }
    }

    public void Die() {
        isDead = true;

        if (ragdol != null)
        {
            ragdol.EnableRagdoll();
            Debug.Log("Ragdoll command sent!");
            
        }
        int ZombieDeathSoundIndex = Random.Range(0, 3);

        ZombieDeathSounds[ZombieDeathSoundIndex].PlayOneShot(ZombieDeathSounds[ZombieDeathSoundIndex].clip);



    }
    void Update()
    {
        
    }
}
