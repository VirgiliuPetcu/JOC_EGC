using UnityEngine;

public class ZombieAttackEvents : MonoBehaviour
{
    public ZombieHandDamage RightHandDamage;


    public void AttackSoundPlay()
    {

        RightHandDamage.AttackSoundPlay();
    }
    public void ResetHit()
    {
        RightHandDamage.ResetHit();
    }
}