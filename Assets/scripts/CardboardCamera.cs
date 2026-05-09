using UnityEngine;

public class CardboardCamera : MonoBehaviour
{
    public Camera leftEye;
    public Camera rightEye;
    public float eyeSeparation = 0.064f;

    void Start()
    {
        leftEye.rect = new Rect(0, 0, 0.5f, 1);
        rightEye.rect = new Rect(0.5f, 0, 0.5f, 1);
        leftEye.transform.localPosition = new Vector3(-eyeSeparation / 2, 0, 0);
        rightEye.transform.localPosition = new Vector3(eyeSeparation / 2, 0, 0);
    }
}
