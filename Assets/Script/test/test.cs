using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test : MonoBehaviour
{
    [SerializeField] Vector3 m_Speed;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("test");
       
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(m_Speed * Time.deltaTime);
        
    }
}
