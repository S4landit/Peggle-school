using System;
using TMPro;
using UnityEngine;

public class PegSc : MonoBehaviour
{
    Renderer lr;
    [SerializeField] private ValueCalc logic;
    [SerializeField] private CircleCollider2D collider;
    [SerializeField] private TextMeshProUGUI pointsTxt;


    public Color col = new Color(0, 0, 0, 1);
    void Start()
    {
        lr = GetComponent<Renderer>();
    }

    }


