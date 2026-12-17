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
    private GameObject MainCam;
    private Comboshit combo;
    private Shake Screenshake;
    [SerializeField] private Color[] hitcol = {Color.white, Color.red, Color.orange, Color.blue};

    public string mycol;
    private Color pegc;

    public Color col = new Color(0, 0, 0, 1);
    void Start()
    {
        MainCam = GameObject.Find("Camera");
        Logic = GameObject.Find("LogicThingIg");
        combo = Logic.GetComponent<Comboshit>();
        Screenshake = MainCam.GetComponent<Shake>();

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
            StartCoroutine(Screenshake.Shaking());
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
