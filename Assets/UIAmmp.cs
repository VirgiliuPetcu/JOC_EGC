using TMPro;
using UnityEngine;

using UnityEngine.UI;
public class UIAmmp : MonoBehaviour
{
    public Text text;
    public  SimpleShoot shootScript;
    public GameObject gun;
    public Image GunImage;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (gun.activeSelf )
        {
            text.enabled = true;
            GunImage.enabled = true;
            text.text = shootScript.GetCurrentMag().ToString() + " / " + shootScript.GetTotalAmmo().ToString();
        }
        else {
            text.enabled = false;
            GunImage.enabled = false;

        }


    }
}
