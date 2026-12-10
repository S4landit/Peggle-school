using System;
using System.Collections.Generic;
using UnityEngine;

public class PegSpawner : MonoBehaviour
{

    [SerializeField]private GameObject Peg;
    [SerializeField]
    private Vector3[] spawncoords ={
        new Vector3(-4.5f, 1.0f, 0f),
        new Vector3(-3.5f, 1.0f, 0f),
        new Vector3(-2.5f, 1.0f, 0f),
        new Vector3(-1.5f, 1.0f, 0f),
        new Vector3(-0.5f, 1.0f, 0f),
        new Vector3(0.5f, 1.0f, 0f),
        new Vector3(1.5f, 1.0f, 0f),
        new Vector3(2.5f, 1.0f, 0f),
        new Vector3(3.5f, 1.0f, 0f),
        new Vector3(4.5f, 1.0f, 0f),
        new Vector3(5.5f, 1.0f, 0f),
        new Vector3(6.5f, 1.0f, 0f),
        new Vector3(7.5f, 1.0f, 0f),
        new Vector3(8.5f, 1.0f, 0f),
        new Vector3(-4.0f, 0.0f, 0f),
        new Vector3(-3.0f, 0.0f, 0f),
        new Vector3(-2.0f, 0.0f, 0f),
        new Vector3(-1.0f, 0.0f, 0f),
        new Vector3(0.0f, 0.0f, 0f),
        new Vector3(1.0f, 0.0f, 0f),
        new Vector3(2.0f, 0.0f, 0f),
        new Vector3(3.0f, 0.0f, 0f),
        new Vector3(4.0f, 0.0f, 0f),
        new Vector3(5.0f, 0.0f, 0f),
        new Vector3(6.0f, 0.0f, 0f),
        new Vector3(7.0f, 0.0f, 0f),
        new Vector3(8.0f, 0.0f, 0f),
        new Vector3(-3.5f, -1.0f, 0f),
        new Vector3(-2.5f, -1.0f, 0f),
        new Vector3(-1.5f, -1.0f, 0f),
        new Vector3(-0.5f, -1.0f, 0f),
        new Vector3(0.5f, -1.0f, 0f),
        new Vector3(1.5f, -1.0f, 0f),
        new Vector3(2.5f, -1.0f, 0f),
        new Vector3(3.5f, -1.0f, 0f),
        new Vector3(4.5f, -1.0f, 0f),
        new Vector3(5.5f, -1.0f, 0f),
        new Vector3(6.5f, -1.0f, 0f),
        new Vector3(7.5f, -1.0f, 0f),
        new Vector3(-3.0f, -2.0f, 0f),
        new Vector3(-2.0f, -2.0f, 0f),
        new Vector3(-1.0f, -2.0f, 0f),
        new Vector3(0.0f, -2.0f, 0f),
        new Vector3(1.0f, -2.0f, 0f),
        new Vector3(2.0f, -2.0f, 0f),
        new Vector3(3.0f, -2.0f, 0f),
        new Vector3(4.0f, -2.0f, 0f),
        new Vector3(5.0f, -2.0f, 0f),
        new Vector3(6.0f, -2.0f, 0f),
        new Vector3(7.0f, -2.0f, 0f),
        new Vector3(-2.5f, -3.0f, 0f),
        new Vector3(-1.5f, -3.0f, 0f),
        new Vector3(-0.5f, -3.0f, 0f),
        new Vector3(0.5f, -3.0f, 0f),
        new Vector3(1.5f, -3.0f, 0f),
        new Vector3(2.5f, -3.0f, 0f),
        new Vector3(3.5f, -3.0f, 0f),
        new Vector3(4.5f, -3.0f, 0f),
        new Vector3(5.5f, -3.0f, 0f),
        new Vector3(6.5f, -3.0f, 0f),
        new Vector3(-2.0f, -4.0f, 0f),
        new Vector3(-1.0f, -4.0f, 0f),
        new Vector3(0.0f, -4.0f, 0f),
        new Vector3(1.0f, -4.0f, 0f),
        new Vector3(2.0f, -4.0f, 0f),
        new Vector3(3.0f, -4.0f, 0f),
        new Vector3(4.0f, -4.0f, 0f),
        new Vector3(5.0f, -4.0f, 0f),
        new Vector3(6.0f, -4.0f, 0f), };


    private void Start()
    {
        for (int i = 0; i < spawncoords.Length; i++) {
            Instantiate(Peg, spawncoords[i], Quaternion.identity);

            Console.WriteLine("debug yourself NOW");
        }

    }

    
}
