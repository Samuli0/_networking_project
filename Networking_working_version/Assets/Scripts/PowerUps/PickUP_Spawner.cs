using Unity.Netcode;
using UnityEngine;

public class PickUP_Spawner : NetworkBehaviour
{
    public NetworkObject ObjectToSpawn;
    public bool respawning = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    float timer = 0f;
    public void Respawn()
    {

        timer += Time.deltaTime;

        if (timer >= 12f)
        {
            Instantiate(ObjectToSpawn, Vector3.zero, ObjectToSpawn.transform.rotation, transform);
            NetworkObject.Spawn(ObjectToSpawn); // likely this
            timer = 0f;
            respawning = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (ObjectToSpawn == null) respawning = true;
        if (IsServer)
        {
            if (respawning)
            {

                Respawn();
            }
        }
    }
}
