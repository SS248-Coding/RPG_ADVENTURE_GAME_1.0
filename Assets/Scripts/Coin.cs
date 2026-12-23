using UnityEngine;

public class Coin : MonoBehaviour
{

    public string coinType;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            // Add points to the player's score

            Player playerScript = collision.gameObject.GetComponent<Player>();

            if (coinType == "Bronze")
            {
                playerScript.coinsCollected += 1;
            }
            else if (coinType == "Silver")
            {
                playerScript.coinsCollected += 5;
            }
            else if (coinType == "Gold")
            {
                playerScript.coinsCollected += 10;
            }
         
            

            // Destroy the coin object
            Destroy(gameObject);
        }
    }
}
