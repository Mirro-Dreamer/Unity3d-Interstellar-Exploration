using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LightController : MonoBehaviour
{
    public static LightController instance;

    public Transform Target;

    public GameObject player;

    public float transferTime;
    private float timeCount, timeCount2;
    public bool isComing,isAppearing;

    private Animator anim;

    private void Awake()
    {
        instance = this;    
    }
    // Start is called before the first frame update
    void Start()
    {
        PlayController.instance.isLevel3 = true;
        anim = GetComponent<Animator>();
        timeCount = transferTime;
        timeCount2 = -1;
    }

    // Update is called once per frame
    void Update()
    {

        if (timeCount <= 0)
        {
            player.transform.position = Target.transform.position;
            isComing = false;
            isAppearing = true;
            timeCount2 = transferTime;
            timeCount = transferTime;

            AudioManager.instance.PlaySFX(2);
        }
        else 
        {
            if (isComing)
            {
                timeCount -= Time.deltaTime;
            }
        }

        if (timeCount2 <= 0)
        {
            isAppearing = false;
        }
        else
        {
           timeCount2 -= Time.deltaTime;
            
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            isComing = true;
        }
    }

}
