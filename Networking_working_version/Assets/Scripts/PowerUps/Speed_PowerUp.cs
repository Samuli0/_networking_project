using UnityEngine;

public class Speed_PowerUp : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            
            Player_Controller player = other.GetComponent<Player_Controller>();
            

            Debug.Log("Powerup was hit");

            if (player != null)
            {
                player.MoveDistance = 0.06f;
                //player.BuffExpiration();
                Destroy(this.gameObject);
            }
        }
    }
}
