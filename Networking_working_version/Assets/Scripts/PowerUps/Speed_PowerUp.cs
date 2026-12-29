using UnityEngine;
using Unity.Netcode;

public class Speed_PowerUp : NetworkBehaviour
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

        if (IsServer)
        {
            if (other.CompareTag("Player"))
            {
                Player_Controller player = other.GetComponent<Player_Controller>();


                Debug.Log("Powerup was hit");

                if (player != null)
                {
                    //player.MoveDistance = 0.06f;
                    player.SetSpeedRpc(0.06f);
                    //player.BuffExpiration();
                    //Destroy(this.gameObject);
                    NetworkObject.Despawn();
                }
            }
        }
    }
}
