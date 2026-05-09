using UnityEngine;

public class HeadTracking : MonoBehaviour
{
    void Start()
    {
        Input.gyro.enabled = true;
    }

    void Update()
    {
        Quaternion gyro = Input.gyro.attitude;

        // Converte do sistema de coordenadas do giroscópio pro Unity
        Quaternion fixedGyro = new Quaternion(gyro.x, gyro.y, -gyro.z, -gyro.w);

        transform.localRotation = Quaternion.Euler(90f, 0f, 0f) * fixedGyro;
    }
}