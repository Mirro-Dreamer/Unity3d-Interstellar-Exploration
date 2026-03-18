using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class PlayController : MonoBehaviour
{
    public static PlayController instance;

    [Header("基础功能")]
    public float moveSpeed;
    public Rigidbody2D theRB;

    private Animator anim;

    private SpriteRenderer theSR;

    public bool stopImput;

    public bool isLevel3;

    public static bool canAttack;
    [Header("攻击设置")]
    public GameObject attackbox;


    public static bool canMove;
    [Header("拖拽设置")]
    public GameObject boxDetector;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        theSR = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

        if (!PauseMenu.instance.isPaused && !stopImput) 
        {
            theRB.velocity = new Vector2(moveSpeed * Input.GetAxis("Horizontal"), theRB.velocity.y);
            theRB.velocity = new Vector2(theRB.velocity.x, moveSpeed * Input.GetAxis("Vertical"));

            if (theRB.velocity.x < 0)
            {
                theSR.flipX = true;
            }
            else if (theRB.velocity.x > 0)
            {
                theSR.flipX = false;
            }

            if (Input.GetKey(KeyCode.J) && canAttack)
            {
                anim.SetBool("Attack", true);
                attackbox.SetActive(true);
            }
            else 
            {
                anim.SetBool("Attack", false);
                attackbox.SetActive(false);
            }

            if (Input.GetKey(KeyCode.M) && canMove)
            {
                boxDetector.SetActive(true);
            }
            else 
            {
                boxDetector.SetActive(false);
            }

            anim.SetFloat("moveSpeed", Mathf.Max(Mathf.Abs(theRB.velocity.x), Mathf.Abs(theRB.velocity.y)));
        }
        if (isLevel3)
        {
            anim.SetBool("Transfering", LightController.instance.isComing);
            anim.SetBool("Appearing", LightController.instance.isAppearing);
        }
    }
}
