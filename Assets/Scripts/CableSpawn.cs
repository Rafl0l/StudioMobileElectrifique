using NUnit.Framework;
using System;
using UnityEngine;
using System.Collections.Generic;

public class CableSpawn : MonoBehaviour
{
    [SerializeField] private GameObject boutCable;

    [SerializeField] private GameObject baseCable;

    [SerializeField] private List<GameObject> listeCable = new List<GameObject>() ;

    [ContextMenu("SpawnCable")]
    private void SpawnCable()
    {
        GameObject CableClone = Instantiate(boutCable, Vector3.zero, Quaternion.identity);
        CableClone.transform.parent = baseCable.transform.parent;
        CableClone.transform.localPosition = new Vector3(listeCable[listeCable.Count-1].transform.localPosition.x, -0.04f, 0);
        HingeJoint2D cableJoint = CableClone.GetComponent<HingeJoint2D>();
        cableJoint.connectedBody = listeCable[listeCable.Count-1].GetComponent<Rigidbody2D>();
        baseCable.GetComponent<HingeJoint2D>().connectedBody = CableClone.GetComponent<Rigidbody2D>();
        listeCable.Add(CableClone);       
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
