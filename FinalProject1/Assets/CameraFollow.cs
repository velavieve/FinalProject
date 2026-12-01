

//////////////////////////////////////////////////////

// Assignment/Lab/Project: Roll a Ball

//Name: Genevieve Greene

//Section: 2026FA.SGD.113.2171

//Instructor:Ven Lewis

// Date:11/23/2026

//////////////////////////////////////////////////////

using UnityEngine;

public class CameraFollow : MonoBehaviour

{
    public Transform player;

    public Vector3 offset = new Vector3(0, 8, -8f);

    void LateUpdate()
    {
        if (player != null)
        {
            transform.position = player.position + offset;
            transform.LookAt(player);
        }
    }
}