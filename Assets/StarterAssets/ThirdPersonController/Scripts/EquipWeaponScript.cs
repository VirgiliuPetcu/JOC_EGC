using StarterAssets;
using System;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class EquipWeaponScript : MonoBehaviour
{
    [SerializeField] private GameObject weaponObject;
    [SerializeField] private Transform weaponHolder;
    [SerializeField] private StarterAssetsInputs starterAssetsInputs;


    public bool IsActiveWeapon() {
        return weaponObject.activeSelf;

    }
    private void Awake()
    {
        starterAssetsInputs = GetComponent<StarterAssetsInputs>();
       
        
    }
    private void Start()
    {
        if (weaponObject != null)
        {
            weaponObject.SetActive(false);
        }
        
    }

    private void Update()
    {

        if (starterAssetsInputs.SecondaryEquipped) {
       
            if (weaponObject != null) {
               
                weaponObject.SetActive(true);
                weaponObject.transform.SetParent(weaponHolder);
                weaponObject.transform.localPosition = Vector3.zero;
                weaponObject.transform.localRotation = Quaternion.Euler(Vector3.zero);
                starterAssetsInputs.SecondaryEquipped = false;
            }
        }
        if (starterAssetsInputs.PressedF)
        {
            
            weaponObject.SetActive(false);
            starterAssetsInputs.PressedF = false;
        }
      
    }

}
