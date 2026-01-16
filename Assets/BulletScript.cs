using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public float Damage;
    public CapsulecastCommand BulletCollider;
    void Start()
    {

    }


    void OnCollisionEnter(Collision collision)
    {

   
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            Debug.Log("Bullet hit enemy");
            HealthComponent enemyHealth = collision.gameObject.GetComponent<HealthComponent>();
            AiLocomotion aiLocomotion = collision.gameObject.GetComponent<AiLocomotion>();


            if (enemyHealth != null)
            {
                
                enemyHealth.TakeDamage(Damage);
                aiLocomotion.ChaseMode = true;

            }
        }


    }
    void Update()
    {

    }
}
