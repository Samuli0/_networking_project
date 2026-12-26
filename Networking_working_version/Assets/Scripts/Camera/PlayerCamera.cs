/*///
using NUnit.Framework.Constraints;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public int cameraID;
    public Player_Controller controller;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //gameObject.transform.position = controller.transform.position + Vector3.back;

    }
}
//*///

//*/// ----- gpt
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    private Player_Controller controller;

    // Camera offset
    public Vector3 offset = new Vector3(0, 5, -9);

    public void SetTarget(Player_Controller target)
    {
        controller = target;
    }

    void LateUpdate()
    {
        if (controller == null) return;

        if (!controller.IsOwner) return;

        transform.localPosition = offset;
    }
}
//*///