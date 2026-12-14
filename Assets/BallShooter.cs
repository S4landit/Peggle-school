using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.InputSystem;

public class BallShooter : MonoBehaviour
{
    [SerializeField] private ballscript bs;
    [SerializeField] private GameObject ball;
    [SerializeField] private ValueCalc logic;

    [SerializeField] private float chargeSpeed = 3f;
    [SerializeField] private float maxCharge = 2f;
    public float chargeTime;
    private bool isCharging;

    private SpriteRenderer lr;
    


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
            }
        }
        if (Input.GetKeyUp(KeyCode.Space) && lst.Count == 0 && !logic.finished)
        {
            lst.Add(Instantiate(ball));
            lst[0].transform.position = transform.position - transform.up * offset;
            bs = lst[0].GetComponent<ballscript>();
            bs.direction = -transform.up;
            if (chargeTime  < 0.3f) {
                bs.Falldown();
            }
            logic.balls = logic.balls - 1;
            logic.UpdateTxt();
        }



        //if (Input.GetKeyDown(KeyCode.Space) && lst.Count == 0 && !logic.finished) {
        //    //while (Input.GetKey(KeyCode.Space)) {
        //    //    ballforce += 0.1f * Time.deltaTime;
        //    //    colCharge -= 25f;
        //    //    ChangeColor(colCharge);
        //    //}
        //    lst.Add(Instantiate(ball));
        //    lst[0].transform.position = transform.position - transform.up * offset;
        //    bs = lst[0].GetComponent<ballscript>();
        //    bs.direction = -transform.up;
        //    //bs.shootforce = ballforce; 
        //    logic.balls = logic.balls - 1;
        //    logic.UpdateTxt();
        //    ballforce = 0f;
        //    //colCharge = 255;
        //    //ChangeColor(colCharge);
        //}
        if (logic.balls == 0 && lst.Count == 0) {
            logic.GameOver();
        }
    }
}

