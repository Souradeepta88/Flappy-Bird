using System;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipe;
    public float SpawnRate = 2;
    public float timer = 0;
    public float heightofset = 10;
    public LogicManager logic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicManager>();
        spawn();
    }
    
    // Update is called once per frame
    void Update()
    {
        if (timer < SpawnRate)
        {
            timer += Time.deltaTime;
        }

        else
        {
            spawn();
            timer = 0;
        }
    }

    void spawn()
    {
        if (!logic.GameOver)
        {
            float lowestpoint = transform.position.y - heightofset;
            float highestpoint = transform.position.y + heightofset;

            Instantiate(pipe, new Vector3(transform.position.x, UnityEngine.Random.Range(lowestpoint, highestpoint), 0), transform.rotation);
        }
    }
}
