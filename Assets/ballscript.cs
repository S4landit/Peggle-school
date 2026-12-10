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

    private bool bounced = false;

    [SerializeField] private float dif = 1.5f;
    private GameObject logic;
    
    private GameObject launcher;


    [SerializeField] private int ChipsUp = 5;

    void Start() {
        logic = GameObject.Find("LogicThingIg");
        launcher = GameObject.Find("BallLauncher");
        bounces = MultBounces - 1f;


    }
    private void Update()
    {
        transform.position += direction * Time.deltaTime * speed;
        if (bounces >= MultBounces)
        {
            logic.GetComponent<ValueCalc>().Mult += logic.GetComponent<ValueCalc>().levelMult;
            bounces = 0;
            logic.GetComponent<ValueCalc>().UpdateTxt(); 
            MultBounces = MultBounces * 1.25f;
            
            //logic.UpdateTxt();
        }

        if (gameObject.transform.position.y < -5.5)
        {
            logic.GetComponent<ValueCalc>().UpdateScore();
            logic.GetComponent<ValueCalc>().Chips = 0; logic.GetComponent<ValueCalc>().Mult = 0;
            launcher.GetComponent<BallShooter>().lst.Remove(gameObject);
            Destroy(gameObject);
        }
            

        
    }

    void OnCollisionEnter2D(Collision2D collider)
    {
        if (collider.gameObject.CompareTag("bar") || collider.gameObject.CompareTag("peg")) {
            if (!bounced) {
                bounced = true;
                rb.gravityScale = RbGscale;
                speed = 0;
            }
        }
        if (collider.gameObject.CompareTag("peg"))
        {
            logic.GetComponent<ValueCalc>().Chips += ChipsUp;
            bounces += 1;
            logic.GetComponent<ValueCalc>().UpdateTxt();
            logic.GetComponent<ValueCalc>().playsfx("Pong");
        }
    }
}


