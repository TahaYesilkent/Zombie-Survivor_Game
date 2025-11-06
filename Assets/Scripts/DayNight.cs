using UnityEngine;

public class DayNight : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.RotateAround(new Vector3(250f, 0, 250f), Vector3.right, 2f * Time.deltaTime);
    }
}
