using UnityEngine;

public class BackgroundRotation : MonoBehaviour
{
    float rotation;
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        rotation += Time.deltaTime;
        transform.rotation = Quaternion.Euler(rotation * speed,90f,-90f);
    }
}
