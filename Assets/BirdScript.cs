using Unity.VisualScripting;
using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public float flapStrength;
    public LogicManager logic;
    public bool alive = true;
    public float upperbound;
    public float lowerbound;

    public Transform leftWing;
    public Transform rightWing;

    public float wingFlapAngle = 30f;
    public float wingFlapSpeed = 10f;

    private float targetWingrotation = 0f;
    private Quaternion leftWingBaseRotation;
    private Quaternion rightWingBaseRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicManager>();
        
        float camHeight = Camera.main.orthographicSize;
        float camY = Camera.main.transform.position.y;

        upperbound = camY + camHeight + 1f;
        lowerbound = camY - camHeight - 1f;

        if(leftWing != null)
        {
            leftWingBaseRotation = leftWing.localRotation;
        }

        if(rightWing != null)
        {
            rightWingBaseRotation = rightWing.localRotation;
        }

}

    // Update is called once per frame
    void Update() 
        {
        if (Input.GetKeyDown(KeyCode.Space) && alive == true) {
                myRigidBody.linearVelocity = Vector2.up * flapStrength;

            targetWingrotation = wingFlapAngle;
            }

        float flap = Mathf.Sin(Time.time * wingFlapSpeed * Mathf.Deg2Rad) * wingFlapAngle;

        if (leftWing != null)
            leftWing.localRotation = leftWingBaseRotation * Quaternion.Euler(0, 0 , flap );

        if (rightWing != null)
            rightWing.localRotation = rightWingBaseRotation * Quaternion.Euler(0, 0, -flap);

        upperoutofrange();
        loweroutofrange();
        }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameover();
        alive = false;
    }

    public void  upperoutofrange()
    {
        if (transform.position.y > upperbound)
        {
            logic.gameover();
            alive = false;
        }
    }

    public void loweroutofrange()
    {
        if(transform.position.y < lowerbound)
        {
            logic.gameover();
            alive = false;
        }
    }
}