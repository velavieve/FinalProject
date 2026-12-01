
//////////////////////////////////////////////////////

// Assignment/Lab/Project: Roll a Ball

//Name: Genevieve Greene

//Section: 2026FA.SGD.113.2171

//Instructor:Ven Lewis

// Date:11/23/2026

//////////////////////////////////////////////////////


using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public int hp;
    public GameManager gameManager;
    public float speed = 5f;

    private float normalSpeed;
    private Vector3 movement;
    private Rigidbody rb;

    public bool isInvincible = false;

    public AudioSource audioSource;
    public AudioClip bombSound;
    public AudioClip coinSound;
    public AudioClip potionSound;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        hp = 100;
        normalSpeed = speed;
        gameManager.UpdateData(hp);
    }

    void FixedUpdate()
    {
        Vector3 move = movement * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);
    }

    void Update()
    { // red potion 4 invciniviblitygioty
        
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        
        movement = new Vector3(x, 0f, z).normalized;
        
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (!isInvincible && gameManager.potions[0] > 0)
            {
                gameManager.potions[0]--;
                isInvincible = true;
                gameManager.UpdateData(hp);

                Invoke("EndInvincibility", 10f);
            }
        }

        if (Input.GetKeyDown(KeyCode.G)) // green pot for healll
        {
            if (gameManager.potions[1] > 0)
            {
                gameManager.potions[1]--;
                hp = Mathf.Min(hp + 10, 100); // heal by 10 w/o going over 100
                gameManager.UpdateData(hp);
            }
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            if (gameManager.potions[2] > 0 && Mathf.Approximately(speed, normalSpeed))
            {
                gameManager.potions[2]--;
                speed = normalSpeed * 2f; // increase speed !
                gameManager.UpdateData(hp);
                Invoke("EndSprint", 8f);  // potion over
            }
        }
        
    }

    public void EndInvincibility() // bye bye not hurting
    {
        isInvincible = false;
    }

    public void EndSprint() // bye bye fast
    {
        speed = normalSpeed;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Bomb"))  // if its a bomb u lose hp
        {
            if (!isInvincible)
            {
                PlaySound(bombSound);
                hp -= 10;
                gameManager.UpdateData(hp);
                Destroy(other.gameObject);
                if (hp <= 0)
                {
                    gameManager.HandleGameOver();
                }
            }
        }

        if (other.gameObject.CompareTag("Coin"))  // sees what the object is that ur colliding with and acts accordingly
        {
            PlaySound(coinSound);
            gameManager.coins++;
            gameManager.UpdateData(hp);
            gameManager.CheckLevelWin();
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("RedPotion"))
        {
            PlaySound(potionSound);
            gameManager.potions[0]++;
            gameManager.UpdateData(hp);
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("BluePotion"))
        {
            PlaySound(potionSound);
            gameManager.potions[1]++;
            gameManager.UpdateData(hp);
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("GreenPotion"))
        {
            PlaySound(potionSound);
            gameManager.potions[2]++;
            gameManager.UpdateData(hp);
            Destroy(other.gameObject);
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

}

