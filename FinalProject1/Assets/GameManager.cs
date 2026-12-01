//////////////////////////////////////////////////////

// Assignment/Lab/Project: Roll a Ball

//Name: Genevieve Greene

//Section: 2026FA.SGD.113.2171

//Instructor:Ven Lewis

// Date:11/23/2026

//////////////////////////////////////////////////////
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int[] potions = new int[3];
    public int coins = 0;

    public GameObject GameOver;
    public GameObject YouWin;

    public TMP_Text redPotiontext;
    public TMP_Text greenPotiontext;
    public TMP_Text bluePotiontext;
    public TMP_Text coinsText;
    public TMP_Text healthText;

    void Start()
    {
        coins = 0;
        for (int i = 0; i < potions.Length; i++) // start game w/ no potions or mulaa
        {
            potions[i] = 0;
        }

        GameOver.SetActive(false);
        YouWin.SetActive(false); //hides panels
    }

    public void UpdateData(int hp)
    {
        redPotiontext.text = "Red Potions:" + potions[0];
        greenPotiontext.text = "Green Potions:" + potions[1];
        bluePotiontext.text = "Blue Potions:" + potions[2];

        coinsText.text = "Coins: " + coins;
        healthText.text = "Health: " + hp;
    }

    public void HandleGameOver()
    {
        GameOver.SetActive(true);
    }

    public void CheckLevelWin()
    {
        if (coins >= 10)
        {
            YouWin.SetActive(true); // you win when 10 coins are collected
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene("LevelOne"); // restart 2 lvl 1
    }

    public void GotoNextLevel()
    {
        Debug.Log("Bleeehhhh");
    }
    
    public void EndGame()
    {
        Application.Quit(); // quits
    }

}
