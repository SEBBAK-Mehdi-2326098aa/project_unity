using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [SerializeField] Vector3 m_AngleSpeed;
    [SerializeField] Space m_Space;
    // Start is called before the first frame update
    void Start()
    {
    // Si je veux faire en sorte qu'elle soit pas syncro' 
    //   transform.Rotate(m_AngleSpeed * Random.Range(0,1.0f));
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(m_AngleSpeed * Time.deltaTime, m_Space);
        
    }
}
