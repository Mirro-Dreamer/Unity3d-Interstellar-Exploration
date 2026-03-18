using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    public static Pickup instance;

    public bool isBlue,isYellow,isRed;

    private bool isCollected;

    public GameObject pickupEffect;

    public GameObject pickupUI;

    public bool attack;
    public bool move;

    private void Awake()
    {
        instance = this;
    }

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
        if (other.CompareTag("Player") && !isCollected)
        {
            if (isBlue)
            {
                LevelManager.instance.energyCollected++;

                UIController.instance.UpdateEnergyCount();

                //AudioManager.instance.PlaySFX(6);
            }
            else if (isRed)
            {
                setAttacked();

                UIController.instance.fadeScreen.gameObject.SetActive(false);
                pickupUI.SetActive(true);
            }
            else if (isYellow) 
            {
                setmovement();

                UIController.instance.fadeScreen.gameObject.SetActive(false);
                pickupUI.SetActive(true);
            }

            isCollected = true;
            Destroy(gameObject);


            Instantiate(pickupEffect, transform.position, transform.rotation);

            AudioManager.instance.PlaySFX(1);
        }
    }
    
    public static void setAttacked() 
    {
        PlayController.canAttack=true;
    }

    public static void setmovement()
    {
        PlayController.canMove = true;
    }

}
