using System.Collections.Generic;
using UnityEngine;

public class PegSpawner : MonoBehaviour
{

    [SerializeField]private GameObject Peg;
    [SerializeField] private float screenleft = -4.5f;
    [SerializeField] private float screenright = 9.5f;
    [SerializeField] private float screentop = 1f;
    [SerializeField] private float screenbottom = -4.5f;

    private float rptX;
    private float rptY;

    private Vector3[] Spawn;

    [SerializeField] private List<Vector3> spawncoords = new List<Vector3>() { };
    [SerializeField]
    private string[] colours = {
        "red", "green", "blue", "yellow"
    };
    private void Start()
    {
        rptX = screenleft;
        rptY = screentop;


        Spawn = GenerateSpawn();


        for (int i = 0; i < Spawn.Length; i++) {
            Instantiate(Peg, Spawn[i], Quaternion.identity);
        }

    }
    private Vector3[] GenerateSpawn() {
        while (rptY > screenbottom)
        {
            while (rptX < screenright)
            {
                spawncoords.Add(new Vector3(rptX, rptY, 0));
                rptX++;
            }
            rptY--;
            screenleft += 0.5f;
            rptX = screenleft;
            screenright -= 0.5f;
        }
        return(spawncoords.ToArray());
        }
    }


