using UnityEngine;

public class WaterMover : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        // Beweeg altijd naar negatieve Z-as in wereldruimte
        transform.Translate(Vector3.back * speed * Time.deltaTime, Space.World);

        if (transform.position.z < -30f)
        {
            Destroy(gameObject);
        }
    }
}