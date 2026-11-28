using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class Task2 : MonoBehaviour
{
    [SerializeField] private GameObject point1;
    [SerializeField] private GameObject point2;
    [SerializeField] private GameObject go1;
    [SerializeField] private GameObject go2;
    void Start()
    {
    }

    private void Update()
    {
        if (go1.transform.position == point1.transform.position && go2.transform.position == point2.transform.position)
        {
            go1.transform.position = Vector3.MoveTowards(go1.transform.position,
            point2.transform.position, 0.05f);
            go2.transform.position = Vector3.MoveTowards(go2.transform.position,
                point1.transform.position, 0.05f);
        }
        else if (go1.transform.position == point2.transform.position && go2.transform.position == point1.transform.position)
        {
            go2.transform.position = Vector3.MoveTowards(go2.transform.position,
            point2.transform.position, 0.05f);
            go1.transform.position = Vector3.MoveTowards(go1.transform.position,
                point1.transform.position, 0.05f);
        }
    }
}
