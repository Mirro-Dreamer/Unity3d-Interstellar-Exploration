using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestoryEnemy : MonoBehaviour
{

    public float killTime;
    private float killCount;

    // Start is called before the first frame update
    void Start()
    {
        killCount = killTime;
    }

    // Update is called once per frame
    void Update()
    {
 
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Enemy") 
        {
            AudioManager.instance.PlaySFX(0);

            killCount -= Time.deltaTime;
            if (killCount <= 0) 
            {
                other.gameObject.SetActive(false);
            }
        }
    }
}
