using System;
using System.Collections;
using UnityEngine;

public class PegSc : MonoBehaviour
{
    private SpriteRenderer lr;
    [SerializeField] private CircleCollider2D collider;

    [SerializeField] private int HP = 4;

    [SerializeField] private Color[] hitcol = {Color.peru, Color.red, Color.orange, Color.blue};

    public Color col = new Color(0, 0, 0, 1);
    void Start()
    {
        lr = GetComponent<SpriteRenderer>();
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
    private IEnumerator ColorBlink()
    {
        lr.color = hitcol[HP];
        yield return new WaitForSeconds(0.1f);
        lr.color = Color.white;
    }
}
