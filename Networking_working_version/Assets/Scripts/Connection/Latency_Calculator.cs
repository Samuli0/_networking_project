using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class Latency_Calculator : MonoBehaviour
{
    public TextMeshProUGUI latencyText;

    List<ulong> samples = new List<ulong>();

    private float i_timer = 0f; // interval timer
    float interval = 0.2f;// 5/s tic rate
    float total = 5f;// total time for samples
    ulong totalValue;

    private void Update()
    {
        var nm = NetworkManager.Singleton;

            i_timer += Time.deltaTime;
            if (i_timer >= interval)
            {
            ulong clientId = nm.NetworkConfig.NetworkTransport.ServerClientId; // use for testing
            //ulong clientId = nm.LocalClientId; 
            // localClientId always gets a 0 on local device switch when using external device

            ulong latency = nm.NetworkConfig.NetworkTransport.GetCurrentRtt(clientId);

                samples.Add(latency);
            i_timer = 0f;

        }
        
        int maxSamples = Mathf.CeilToInt(total / interval);

        while (samples.Count > maxSamples)
        {
            samples.RemoveAt(0);
        }

        foreach (ulong latency in samples) // add all samples together
        {
            totalValue += latency;
        }

        if (samples.Count == 0) return;
        totalValue = totalValue / (ulong)samples.Count; // get average latency for last 5 sec
        
        
        latencyText.text = "Latency: " + totalValue + " ms"; // send to client..
                                                             // bug -- sends to all existing old clients

        totalValue = 0;
    }
}
