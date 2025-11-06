using UnityEngine;

public class Game_Control : MonoBehaviour
{
    public GameObject zombi;
    private float timeCounter;
    private float timeFormation = 10f; 

    void Start()
    {
        timeCounter = timeFormation;
    }

    
    void Update()
    {
        timeCounter -= Time.deltaTime;

        if (timeCounter < 0)
        {
            // 1. Zombi oluþtur
            Vector3 position = new Vector3(Random.Range(350f, 117f), 20f, Random.Range(160f, 328f));
            Instantiate(zombi, position, Quaternion.identity);

            
            timeCounter = timeFormation;
        }
    }
}