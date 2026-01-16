using Unity.VisualScripting;
using UnityEngine;

public class HitBoxScript : MonoBehaviour
{
  public HealthComponent healthComponent;
    public PlayerHealth playerHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void OnCollisionEnter(Collision collision)
    {
        BulletScript bullet = collision.gameObject.GetComponent<BulletScript>();
        if (bullet != null) { 
           
            Debug.Log("Hitbox hit by bullet, health now: " + healthComponent.CurrentHealth);
        }
      
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
