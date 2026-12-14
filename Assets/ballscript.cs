using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ballscript : MonoBehaviour
{

    [SerializeField] private CircleCollider2D collider;
    public Rigidbody2D rb;
    public Vector3 direction = Vector3.zero;
    
    [SerializeField] private float MultBounces = 4f;
    private float bounces;

    public float speed = 18f;
    [SerializeField] private float RbGscale = 2f; 

    private bool falls = false;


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

        if (!falls) speed = speed * ballShooter.chargeTime;
    }

    private void Update()
    {
        transform.position += direction * Time.deltaTime * speed;
        if (bounces >= MultBounces)
        {
            logic.Mult += logic.levelMult;
            bounces = 0;
            logic.UpdateTxt(); 
            MultBounces = MultBounces * 1.25f;
        }

        if (gameObject.transform.position.y < -5.5)
        {
            logic.UpdateScore();
            logic.Chips = 0; logic.Mult = 0;
            launcher.GetComponent<BallShooter>().lst.Remove(gameObject);
            Destroy(gameObject);

            ballShooter.chargeTime = 0;
        }
            
        //if (falls)
        
    }
    public void Falldown()
    {
        falls = true;
        speed = 0;
        rb.gravityScale = RbGscale;
    }
    void OnCollisionEnter2D(Collision2D collider)
    {
        if (collider.gameObject.CompareTag("bar") || collider.gameObject.CompareTag("peg")) {
            if (!falls) {
                Falldown();
            }
        }
        if (collider.gameObject.CompareTag("peg"))
        {
            logic.Chips += ChipsUp;
            bounces += 1;
            logic.UpdateTxt();
            logic.playsfx("Pong");
        }
    }
}


