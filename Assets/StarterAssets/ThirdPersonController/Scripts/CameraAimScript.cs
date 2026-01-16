using Cinemachine;
using JetBrains.Annotations;
using StarterAssets;

using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.VFX;
public class CameraAimScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]private CinemachineVirtualCamera aimVirtualCamera;
    [SerializeField] private float normalSensitivity;
    [SerializeField] private float AimSensitivity;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Rig ikRig;
    [SerializeField] private EquipWeaponScript equipWeaponScript;
    [SerializeField] private TwoBoneIKConstraint LeftHandIK;
    [SerializeField] private Transform TargetObject;
    [SerializeField] private Animator GunAnimator;

    private StarterAssetsInputs starterAssetsInputs;
    private ThirdPersonController thirdPersonController;
    private void Awake()
    {
        thirdPersonController = GetComponent<ThirdPersonController>();
        starterAssetsInputs = GetComponent<StarterAssetsInputs>();
        playerAnimator = GetComponent<Animator>();
        ikRig = GetComponentInChildren<Rig>();
        equipWeaponScript = GetComponent<EquipWeaponScript>();
        LeftHandIK = GetComponentInChildren<TwoBoneIKConstraint>();
    }


    void ReloadAnimationEventStart() {
        IkRigAimLogic(false);
        playerAnimator.SetLayerWeight(1, 1f);
    }
    void ReloadAnimationEventEnd()
    {
        AnimatorAimLogic(false);
        playerAnimator.SetLayerWeight(1, 0f);
    }

     public void AnimatorAimLogic(bool on) {
        if (on)
        {
            playerAnimator.SetLayerWeight(1, Mathf.Lerp(playerAnimator.GetLayerWeight(1), 1f, Time.deltaTime * 10f));

        }
        else {
            playerAnimator.SetLayerWeight(1, Mathf.Lerp(playerAnimator.GetLayerWeight(1), 0f, Time.deltaTime * 10f));
        }
    }
    void IkRigAimLogic(bool on ) {

        if (on)
        {
            ikRig.weight = Mathf.Lerp(ikRig.weight, 1f, Time.deltaTime * 10f);
        }
        else {
            ikRig.weight = Mathf.Lerp(ikRig.weight, 0f, Time.deltaTime * 10f);
        }
    }

    private void Update()
    {

        Vector3 mouseWorldPosition = Vector3.zero;
        Vector2 ScreenPoint = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Ray ray = Camera.main.ScreenPointToRay(ScreenPoint);

        if (Physics.Raycast(ray, out RaycastHit raycastHit, 999f))
        {
            mouseWorldPosition = raycastHit.point;
          
        }
        TargetObject.position = mouseWorldPosition;

        if (playerAnimator.GetBool("Reload")) {
            return;
        }

        if (starterAssetsInputs.aim == true)
        {
            aimVirtualCamera.gameObject.SetActive(true);
            thirdPersonController.SetRotateOnMove(false);
            thirdPersonController.SetSensitivity(AimSensitivity);


            Vector3 worldAimTarget = mouseWorldPosition;
            worldAimTarget.y = transform.position.y;
            Vector3 aimDirection = (worldAimTarget - transform.position).normalized;
            
            transform.forward = Vector3.Lerp(transform.forward, aimDirection, Time.deltaTime * 20f);

            if (equipWeaponScript.IsActiveWeapon())
            {
                AnimatorAimLogic(true);
                IkRigAimLogic(true);
            }
            
        }
        else {
            thirdPersonController.SetRotateOnMove(true);
            aimVirtualCamera.gameObject.SetActive(false);
            thirdPersonController.SetSensitivity(normalSensitivity);
          
                AnimatorAimLogic(false);
                IkRigAimLogic(false);
            
        }


        
    }
}
