using System.Collections;
using TMPro;
using UnityEngine;

public class ValueCalc : MonoBehaviour
{
    private float Score = 0f;

    private float RequiredScore = 300f; // Formule is: ((base*2)/6)*8
    [SerializeField] private float highscore = 0f;

    [SerializeField] private TextMeshProUGUI ScoreTxt;
    [SerializeField] private TextMeshProUGUI RScoreTxt;
    [SerializeField] private AudioSource pongWav;
    [SerializeField] private TextMeshProUGUI ChipsTxt;
    [SerializeField] private TextMeshProUGUI MultTxt;
    [SerializeField] private TextMeshProUGUI BallsTxt;

    [SerializeField] private TextMeshProUGUI ScoreTxt2;
    [SerializeField] private GameObject TxT2Obj;
    [SerializeField] private GameObject winUI;
    [SerializeField] private GameObject loseUI;
    public bool finished = false;
    private PegSpawner pegspawn;
    public float Chips = 0f;
    public float Mult = 0f;
    public float levelMult = 1;
    public int balls = 4;
    private void Start()
    {
        ScoreTxt.text = Score.ToString();
        RScoreTxt.text = RequiredScore.ToString();
        ChipsTxt.text = Chips.ToString();
        MultTxt.text = Mult.ToString();
        BallsTxt.text = balls.ToString();

        pegspawn = gameObject.GetComponent<PegSpawner>();
    }

    public void UpdateTxt() {
        ChipsTxt.text = Chips.ToString();
        MultTxt.text = Mult.ToString();
        BallsTxt.text = balls.ToString();

    }
    public void UpdateScore() 
    {
        Score += (Chips * Mult);
        ScoreTxt.text = Score.ToString();
        if (Score > highscore) highscore = Score;
        StartCoroutine(DisplayScore());

        if (Score >= RequiredScore)
        {
            Debug.Log("Blind Over"); //Note to self: Expand on this, make it load a shop and money thing.
            winUI.SetActive(true);
            finished = true;
        }
    }
    public void GameOver() 
    {
        if (Score < RequiredScore) { 
            loseUI.SetActive(true);
            finished = true;
        }
    }
    public void playsfx(string name) {
        switch (name) {
            case "Pong":
                pongWav.Play();
                break;
        }
    }
    private IEnumerator DisplayScore()
    {
        ScoreTxt2.text = (Chips * Mult).ToString();
        TxT2Obj.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        TxT2Obj.SetActive(false);
    }
}
