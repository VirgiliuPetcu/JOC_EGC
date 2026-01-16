using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Nokobot/Modern Guns/Simple Shoot")]
public class SimpleShoot : MonoBehaviour
{
    [Header("Prefab Refrences")]
    public GameObject bulletPrefab;
    public GameObject casingPrefab;
    public GameObject muzzleFlashPrefab;

    [Header("Location Refrences")]
    [SerializeField] private Animator gunAnimator;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Transform barrelLocation;
    [SerializeField] private Transform casingExitLocation;
    [SerializeField] private Transform shootPoint;

    [Header("Settings")]
    [Tooltip("Specify time to destory the casing object")][SerializeField] private float destroyTimer = 2f;
    [Tooltip("Bullet Speed")][SerializeField] private float shotPower = 500f;
    [Tooltip("Casing Ejection Speed")][SerializeField] private float ejectPower = 10;

    [SerializeField] private StarterAssetsInputs starterAssetsInputs;


    [Header("ShootSounds")]
    [SerializeField] private AudioSource shootSound;
    [SerializeField] private AudioSource emptyMagSound;
    [SerializeField] private AudioSource reloadSound;


    [Header("Ammo")]
    [SerializeField] private int MagazineSize = 12;
    [SerializeField] private int TotalAmmo = 36;
    [SerializeField] private int CurrentMag = 12;

    public int GetCurrentMag()
    {
        return CurrentMag;
    }
    public int GetTotalAmmo()
    {
        return TotalAmmo;
    }
    private void OnEnable()
    {
        if (gunAnimator != null)
        {
            gunAnimator.SetBool("Fire", false);
        }
        if (starterAssetsInputs != null)
        {
            starterAssetsInputs.shoot = false;
        }
    }
    void Awake()
    {
        if (barrelLocation == null)
            barrelLocation = transform;

        if (gunAnimator == null) {
            gunAnimator = GetComponentInChildren<Animator>();

        }
        if (shootSound == null) {
            shootSound = GetComponent<AudioSource>();
        }
    }

    bool CanRealod() { 
        return CurrentMag < MagazineSize && TotalAmmo > 0;
    }
    void DisableFireParameter() {
        gunAnimator.SetBool("Fire", false);

    }

    public void ShootLogic() {

        if (CurrentMag > 0)
        {
            gunAnimator.SetBool("Fire", true);
            starterAssetsInputs.shoot = false;
            CurrentMag--;
            if (CurrentMag <= 0)
            {

                starterAssetsInputs.reload = true;


            }
    
        }
        else if (CurrentMag <= 0)
        {
            EmptyMagSoundPlay();
        }
    }
    void Update()
    {

        if (starterAssetsInputs.reload)
        {
            if (CanRealod())
            {
               Debug.Log(CanRealod());
                playerAnimator.SetBool("Reload", true);
            }
            
        }
        //If you want a different input, change it here
        if (starterAssetsInputs.shoot && starterAssetsInputs.aim && !gunAnimator.GetBool("Fire"))
        {
            //Calls animation on the gun that has the relevant animation events that will fire
            ShootLogic();


        }
        else {
            starterAssetsInputs.shoot = false;
            starterAssetsInputs.reload = false;
            DisableFireParameter();
        }
      
    }


    public  void ReloadWeaponSoundPlay() {
        reloadSound.Play();
    }

    public void EmptyMagSoundPlay() { 
        emptyMagSound.PlayOneShot(emptyMagSound.clip);
        starterAssetsInputs.shoot = false;
    }
   public void ReloadWeapon(){
        
            
            if (TotalAmmo - MagazineSize + CurrentMag >= 0) {
                TotalAmmo += (-MagazineSize + CurrentMag);
                CurrentMag = MagazineSize;
            
            }
            else {
                CurrentMag += TotalAmmo;
                TotalAmmo = 0;
            }

           starterAssetsInputs.reload = false;
           playerAnimator.SetBool("Reload", false);
    }
    //This function creates the bullet behavior
    void Shoot()
    {
        
        if (muzzleFlashPrefab)
        {
            //Create the muzzle flash
            GameObject tempFlash;
            tempFlash = Instantiate(muzzleFlashPrefab, barrelLocation.position, barrelLocation.rotation);
            //Destroy the muzzle flash effect
            Destroy(tempFlash, destroyTimer);
        }
       
            shootSound.Play();
       
        //cancels if there's no bullet prefeb
        if (!bulletPrefab)
        { return; }

        Vector3 TargetDirection = shootPoint.position - barrelLocation.position;
        // Create a bullet and add force on it in direction of the barrel
        GameObject tempbullet = Instantiate(bulletPrefab, barrelLocation.position, Quaternion.LookRotation(TargetDirection)) as GameObject;

        tempbullet.GetComponent<Rigidbody>().AddForce(TargetDirection.normalized * shotPower);
        Destroy(tempbullet, destroyTimer);

    }

    //This function creates a casing at the ejection slot
    void CasingRelease()
    {
        //Cancels function if ejection slot hasn't been set or there's no casing
        if (!casingExitLocation || !casingPrefab)
        { return; }

        //Create the casing
        GameObject tempCasing;
        tempCasing = Instantiate(casingPrefab, casingExitLocation.position, casingExitLocation.rotation) as GameObject;
        //Add force on casing to push it out
        tempCasing.GetComponent<Rigidbody>().AddExplosionForce(Random.Range(ejectPower * 0.7f, ejectPower), (casingExitLocation.position - casingExitLocation.right * 0.3f - casingExitLocation.up * 0.6f), 1f);
        //Add torque to make casing spin in random direction
        tempCasing.GetComponent<Rigidbody>().AddTorque(new Vector3(0, Random.Range(100f, 500f), Random.Range(100f, 1000f)), ForceMode.Impulse);

        //Destroy casing after X seconds
        Destroy(tempCasing, destroyTimer);
    }

}
