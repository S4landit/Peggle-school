using UnityEngine;

public class ballscript : MonoBehaviour
{

    [SerializeField] private CircleCollider2D collider;
    public Rigidbody2D rb;
    public Vector3 direction = Vector3.zero;
    
    [SerializeField] private float MultBounces = 4f;
    private float bounces;

    public float speed = 0f;
    [SerializeField] private float RbGscale = 2f; 

    [SerializeField] private float dif = 1.5f;
    private GameObject Calculator;
    private ValueCalc logic;
    private GameObject launcher;
    private BallShooter ballShooter;


    [SerializeField] private int ChipsUp = 5;

    void Start() {
        Calculator = GameObject.Find("LogicThingIg");
        launcher = GameObject.Find("BallLauncher");
        ballShooter = launcher.GetComponent<BallShooter>();
        logic = Calculator.GetComponent<ValueCalc>();
        bounces = MultBounces - 1f;


    }

    private void Update()
    {
        if (bounces >= MultBounces)
        {
            logic.Mult += logic.levelMult;
            bounces = 0;
            logic.UpdateTxt(); 
            MultBounces = MultBounces * dif;
        }

        if (gameObject.transform.position.y < -5.5)
        {
            logic.UpdateScore();
            logic.Chips = 0; logic.Mult = 0;
            launcher.GetComponent<BallShooter>().lst.Remove(gameObject);
            Destroy(gameObject);

            ballShooter.chargeTime = 0;
        }
        
        
    }
    public void Falldown()
    {
        speed = 0;
        rb.gravityScale = RbGscale;
    }

    void OnCollisionEnter2D(Collision2D collider)
    {
        if (collider.gameObject.CompareTag("pegBlue") || collider.gameObject.CompareTag("pegRed") || collider.gameObject.CompareTag("pegGreen") || collider.gameObject.CompareTag("pegYellow"))
        {
            logic.Chips += ChipsUp;
            bounces += 1;
            logic.UpdateTxt();
            logic.playsfx("Pong");
        }
    }

}


