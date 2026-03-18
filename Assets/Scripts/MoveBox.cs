using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveBox : MonoBehaviour
{
    Rigidbody2D boxRB;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Box")
        {
            boxRB = other.GetComponent<Rigidbody2D>();
            boxRB.velocity = new Vector2(PlayController.instance.moveSpeed * Input.GetAxis("Horizontal"),boxRB .velocity.y);
            boxRB.velocity = new Vector2(boxRB.velocity.x,PlayController.instance.moveSpeed * Input.GetAxis("Vertical"));
        }
    }
}
