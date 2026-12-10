using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.InputSystem;

public class BallShooter : MonoBehaviour
{
    [SerializeField] private ballscript bs;
    [SerializeField] private GameObject ball;
    [SerializeField] private ValueCalc logic;
    private Renderer lr;
    private float ballforce = 0f;
    private float colCharge = 255f;
    [SerializeField] private Color col = new Color();


    public List<GameObject> lst = new List<GameObject>();
    public float offset = 1.0f;
    void Start() {
        lr = GetComponent<Renderer>();
        //ChangeColor(colCharge);
    }

    void Update() {

        Vector3 worldmousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 relativePos = worldmousepos - transform.position;
        float rot_z = Mathf.Atan2(relativePos.y, relativePos.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, rot_z + 90);

        if (Input.GetKeyDown(KeyCode.Space) && lst.Count == 0 && !logic.finished) {
            //while (Input.GetKey(KeyCode.Space)) {
            //    ballforce += 0.1f * Time.deltaTime;
            //    colCharge -= 25f;
            //    ChangeColor(colCharge);
            //}
            lst.Add(Instantiate(ball));
            lst[0].transform.position = transform.position - transform.up * offset;
            bs = lst[0].GetComponent<ballscript>();
            bs.direction = -transform.up;
            //bs.shootforce = ballforce; 
            logic.balls = logic.balls - 1;
            logic.UpdateTxt();
            ballforce = 0f;
            //colCharge = 255;
            //ChangeColor(colCharge);
        }
        if (logic.balls == 0 && lst.Count == 0) {
            logic.GameOver();
        }
    }
    private void ChangeColor(float charge) {
        col = new Color(255, charge, charge, 0);
        lr.material.color = col;
    }
}

