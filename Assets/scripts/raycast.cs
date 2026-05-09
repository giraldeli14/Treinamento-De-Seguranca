using UnityEngine;

public class GazeSelector : MonoBehaviour
{
    public float distance = 10f;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distance))
        {
            Debug.Log("Olhando para: " + hit.collider.name);

            if (Input.GetMouseButtonDown(0)) // ou trigger do VR depois
            {
                hit.collider.SendMessage("OnSelect", SendMessageOptions.DontRequireReceiver);
            }
        }
    }
}