using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BoxDetector : MonoBehaviour
{
    Rigidbody2D boxRB;
    public GameObject map1, map2;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Box") 
        {
            other.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
            map1.gameObject.SetActive(false);
            map2.gameObject.SetActive(true);
        }
    }
}
