using UnityEngine;
using Unity.Netcode;
using TMPro;

public class Latency_Calculator : MonoBehaviour
{
    public TextMeshProUGUI latencyText;

    private void Update()
    {
        var nm = NetworkManager.Singleton;

        if (nm == null || !nm.IsConnectedClient)
        {
            latencyText.text = "Latency: -- ms";
            return;
        }

        ulong clientId = nm.LocalClientId;

        double latency = nm.NetworkConfig.NetworkTransport.GetCurrentRtt(clientId);

        latencyText.text = "Latency: " + latency.ToString("F1") + " ms";
    }
}
