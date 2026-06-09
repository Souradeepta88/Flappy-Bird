using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed;
    public LogicManager logic;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
            logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicManager>();

        if (!logic.GameOver)
        {
            transform.position = transform.position + (Vector3.left * moveSpeed);
        }


    }

    // Update is called once per frame
    void Update()
    {
        if (!logic.GameOver)
        {
            transform.position = transform.position + (Vector3.left * moveSpeed * Time.deltaTime);
        }

    }


}
