using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class Connection_Manager : MonoBehaviour
{
    private void Start()// subscribes to listen to connection
    {
        NetworkManager.Singleton.OnClientDisconnectCallback
            += OnDC;
    }
    
    private void OnDestroy()// unsubscribes from listening
    {
        if (NetworkManager.Singleton != null)
        NetworkManager.Singleton.OnClientDisconnectCallback
            -= OnDC;
    }

    private void OnDC(ulong Id)// Checks which client has disconnected and starts coroutine
    {
        if (NetworkManager.Singleton.ShutdownInProgress) return;// ensures manager has shut down

        Debug.Log("disconnected" + Id);
        if (Id == NetworkManager.Singleton.LocalClientId)
        {
            StartCoroutine(ReConnect());
        }
    }
    private IEnumerator ReConnect()// attempt to reconnect
    {
        
        Debug.Log("attempting to reconnect");
        yield return new WaitForSeconds(3f);
        NetworkManager.Singleton.StartClient();
    }

}
