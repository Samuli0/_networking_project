using UnityEngine;


[RequireComponent (typeof(BoxCollider))]
public class CoinSpawner : MonoBehaviour
{
    
    public GameObject ObjectToSpawn;

    // amount of objects
    [Range(1, 100)]
    public int NumberOfObjects = 10;

    // area to spawn coins
    public BoxCollider spawnBox;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnBox = GetComponent<BoxCollider>();
        for (int i = 0; i < NumberOfObjects; i++)
        {
            Vector3 center = spawnBox.center;
            Vector3 pos = new Vector3(  Random.Range(spawnBox.bounds.min.x, spawnBox.bounds.max.x),
                                        Random.Range(spawnBox.bounds.min.y, spawnBox.bounds.max.y),
                                        Random.Range(spawnBox.bounds.min.z, spawnBox.bounds.max.z));

            Instantiate(ObjectToSpawn, pos, ObjectToSpawn.transform.rotation, transform);
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
