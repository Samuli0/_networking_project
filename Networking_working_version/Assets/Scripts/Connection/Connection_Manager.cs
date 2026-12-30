using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class Connection_Manager : MonoBehaviour
{
    private void Start()
    {
        NetworkManager.Singleton.OnClientDisconnectCallback
            += OnDC;
    }
    
    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        NetworkManager.Singleton.OnClientDisconnectCallback
            -= OnDC;
    }

    private void OnDC(ulong Id)
    {
        Debug.Log("disconnected" + Id);
        if (Id == NetworkManager.Singleton.LocalClientId)
        {
            StartCoroutine(ReConnect());
        }
    }
    private IEnumerator ReConnect()
    {
        Debug.Log("attempting to reconnect");
        yield return new WaitForSeconds(3f);
        NetworkManager.Singleton.StartClient();
    }

}
