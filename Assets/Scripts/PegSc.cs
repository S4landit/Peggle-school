using System;
using System.Collections;
using UnityEngine;
using UnityEngine.WSA;

public class PegSc : MonoBehaviour
{
    private SpriteRenderer lr;
    [SerializeField] private CircleCollider2D collider;

    [SerializeField] private int HP = 4;
    private GameObject Logic;
    private Comboshit combo;
    [SerializeField] private Color[] hitcol = {Color.white, Color.red, Color.orange, Color.blue};

    public string mycol;
    private Color pegc;

    public Color col = new Color(0, 0, 0, 1);
    void Start()
    {
        Logic = GameObject.Find("LogicThingIg");
        combo = Logic.GetComponent<Comboshit>();

        lr = GetComponent<SpriteRenderer>();
        pegc = getColor();
        lr.color = pegc;
    }

    void OnCollisionEnter2D(Collision2D collider)
    {
        if (collider.gameObject.CompareTag("ball"))
        {
            HP--;
            StartCoroutine(ColorBlink());

            if (HP <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
    private Color getColor() {
        if (gameObject.CompareTag("pegRed"))
        {
            mycol = "r";
            return Color.red;
        }
        else if (gameObject.CompareTag("pegBlue")) 
        {
            mycol = "b";
            return Color.blue;
        }
        else if (gameObject.CompareTag("pegGreen"))
        {
            mycol = "g";
            return Color.green;
        }
        else if (gameObject.CompareTag("pegYellow"))
        {
            mycol = "y";
            return Color.yellow;
        }

        return Color.white;
    }
    private IEnumerator ColorBlink()
    {
        lr.color = hitcol[HP];
        yield return new WaitForSeconds(0.1f);
        lr.color = pegc;
    }
}
