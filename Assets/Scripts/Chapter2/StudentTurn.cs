using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;

public class StudentTurn : MonoBehaviour
{
    GameObject player;
    float timeElapsed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        timeElapsed += Time.deltaTime;
        if (timeElapsed >= 3)
        {
            Vector3 look = new Vector3(player.transform.position.x - 90, transform.rotation.y, transform.rotation.z);
            transform.LookAt(player.transform);
        }
    }
}
