using UnityEngine;

public class CloudSpawner : MonoBehaviour
{
    public GameObject cloud;
    public float SpawnRate = 2;
    private float time = 0;
    public LogicManager logic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (time < SpawnRate)
        {
            time += Time.deltaTime;
        }

        else
        {
            spawncloud();
            time = 0;
        }

        void spawncloud()
        {
            if (!logic.GameOver)
            {
                Instantiate(cloud, transform.position, transform.rotation);
            }
        }
    }
}
