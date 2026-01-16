using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameLogic : MonoBehaviour
{
  
    public GameObject zombieParent;
    public PlayerHealth playerHealth;
   
    private List<HealthComponent> zombies = new List<HealthComponent>();


    public Text winText; 

    private bool gameEnded = false;

    void Start()
    {
        if (playerHealth == null) { 
            playerHealth = GetComponent<PlayerHealth>();
        }
        if (winText != null)
        {
            winText.text = "";
            winText.gameObject.SetActive(false);
        }

        if (zombieParent != null)
        {
         
            zombies = zombieParent.GetComponentsInChildren<HealthComponent>().ToList();
        }
        else
        {
        
            zombies = FindObjectsOfType<HealthComponent>().ToList();
        }
    }
   
    void Update()
    {

        if (gameEnded) return;
       
        if (playerHealth.isDead) {
            LoseGame();
        }
        if (CheckIfAllDead())
        {
            WinGame();
        }
    }
    void LoseGame() {
        gameEnded = true;
        Debug.Log("Lose!");

        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.color = Color.red;
            winText.text = "YOU LOST!";
            winText.fontSize = 60;
        }
    }

    bool CheckIfAllDead()
    {

        foreach (HealthComponent zombie in zombies)
        {

            if (zombie.isDead == false)
            {
                return false;
            }
        }

        return true;
    }

    void WinGame()
    {
        gameEnded = true;
        Debug.Log("VICTORY!");

        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.color = Color.green;
            winText.text = "YOU WON!";
            winText.fontSize = 60;
        }
    }
}




    