using Unity.VisualScripting;
using UnityEngine;

public class ZombieHandDamage : MonoBehaviour
{
    public int damageAmount = 50;
  
    public  AudioSource ZombieAttackSound;
    bool hit = false;
    private void Start()
    {
     
    }

   public  void AttackSoundPlay() {
        ZombieAttackSound.PlayOneShot(ZombieAttackSound.clip);
    }


   public void ResetHit() {
        hit = false;
   }

    void OnCollisionEnter(Collision collision)
    {
     
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            Debug.Log("Zombie hand hit player");

            PlayerHealth health = collision.gameObject.GetComponentInParent<PlayerHealth>();
            if (health != null && hit == false)
            {
                Debug.Log("TakeDamage");
                health.TakeDamage(damageAmount);
                
                
                hit = true;
            }
        }
    }

  
  
}