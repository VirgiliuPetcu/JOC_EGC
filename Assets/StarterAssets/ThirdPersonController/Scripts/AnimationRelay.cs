using UnityEngine;

public class AnimationRelay : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private SimpleShoot GunScript;

    public void ReloadWeapon() {
        if (GunScript == null)
        {
            GunScript = GetComponentInChildren<SimpleShoot>();

        }
        if (GunScript != null) {
            GunScript.ReloadWeapon();
        }

    }
    public void ReloadWeaponSoundPlay() {

        if (GunScript == null)
        {
            GunScript = GetComponentInChildren<SimpleShoot>();

        }
        if (GunScript != null)
        {
            GunScript.ReloadWeaponSoundPlay();
        }
    }



}
