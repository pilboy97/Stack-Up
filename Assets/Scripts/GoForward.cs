using Unity.VisualScripting;
using UnityEngine;

public class GoForward : MonoBehaviour
{
    public Vector3 target;
    public float speed = 6f;
    public Vector3 vec;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vec = target - transform.position;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        vec = vec.normalized * speed * Time.deltaTime;

        transform.position += vec;
    }
}
