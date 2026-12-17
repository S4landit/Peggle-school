using System.Collections.Generic;
using Unity.Mathematics;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.InputSystem;

public class BallShooter : MonoBehaviour
{
    private ballscript bs;
    [SerializeField] private GameObject ball;
    [SerializeField] private ValueCalc logic;

    [SerializeField] private float chargeSpeed = 1.5f;
    [SerializeField] private float maxCharge = 2f;
    public float chargeTime;
    private bool isCharging;
    [SerializeField] private float force = 1300f;

    private SpriteRenderer lr;
    private Color col;


    public List<GameObject> lst = new List<GameObject>();
    public float offset = 1.0f;


    void Start() {
        lr = GetComponent<SpriteRenderer>();
        //ChangeColor(colCharge);
    }

    void Update() {

        Vector3 worldmousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 relativePos = worldmousepos - transform.position;
        float rot_z = Mathf.Atan2(relativePos.y, relativePos.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, rot_z + 90);

        if (Input.GetKey(KeyCode.Space) && chargeTime < maxCharge) {
            isCharging = true;
            if (isCharging) {
                chargeTime += Time.deltaTime * chargeSpeed;
                lr.color = Color.Lerp(Color.white, Color.red, chargeTime / 2);


            }
        }
        if (Input.GetKeyUp(KeyCode.Space) && lst.Count == 0 && !logic.finished)
        {
            lr.color = Color.white;
            lst.Add(Instantiate(ball));
            lst[0].transform.position = transform.position - transform.up * offset;
            bs = lst[0].GetComponent<ballscript>();
            bs.direction = -transform.up;
            
            if (chargeTime < 0.3f)
            {
                bs.Falldown();
            }
            else {
                bs.transform.rotation = transform.rotation;
                
                bs.rb.AddForce(-bs.transform.up * force * chargeTime, ForceMode2D.Impulse);
            }
            logic.balls = logic.balls - 1;
            logic.UpdateTxt();
        }



        if (logic.balls == 0 && lst.Count == 0) {
            logic.GameOver();
        }
    }
}

