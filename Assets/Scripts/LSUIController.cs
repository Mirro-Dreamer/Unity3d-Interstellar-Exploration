using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LSUIController : MonoBehaviour
{
    public static LSUIController instance;

    public Image fadeScreen;
    public float fadeSpeed;
    private bool shouldFadeToBlack;
    private bool shouldFadeFromBlack;

    public string Level1,Level2,Level3,Level4,Level5;

    // Start is called before the first frame update

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        //FadeFromBlack();
        fadeScreen.gameObject.SetActive(true);
        AudioManager.instance.PlayMenu();
    }

    // Update is called once per frame
    void Update()
    {
        if (shouldFadeToBlack)
        {
            fadeScreen.color = new Color(fadeScreen.color.r, fadeScreen.color.g, fadeScreen.color.b, Mathf.MoveTowards(fadeScreen.color.a, 1f, fadeSpeed * Time.deltaTime));
            if (fadeScreen.color.a == 1f)
            {
                shouldFadeToBlack = false;
            }
        }
        if (shouldFadeFromBlack)
        {
            fadeScreen.color = new Color(fadeScreen.color.r, fadeScreen.color.g, fadeScreen.color.b, Mathf.MoveTowards(fadeScreen.color.a, 0f, fadeSpeed * Time.deltaTime));
            if (fadeScreen.color.a == 0f)
            {
                shouldFadeFromBlack = false;
            }
        }
    }

    public void FadeToBlack()
    {
        shouldFadeToBlack = true;
        shouldFadeFromBlack = false;
    }

    public void FadeFromBlack()
    {
       // Debug.Log("1");
        shouldFadeFromBlack = true;
        shouldFadeToBlack = false;
    }

    public void LoadToLevel1()
    {
        FadeToBlack();

        //yield return new WaitForSeconds(1f /fadeSpeed + .25f);
        SceneManager.LoadScene(Level1);
    }

    public void LoadToLevel2()
    {
        FadeToBlack();

        //yield return new WaitForSeconds(1f /fadeSpeed + .25f);
        SceneManager.LoadScene(Level2);
    }
    public void LoadToLevel3()
    {
        FadeToBlack();

        //yield return new WaitForSeconds(1f /fadeSpeed + .25f);
        SceneManager.LoadScene(Level3);
    }

    public void LoadToLevel4()
    {
        FadeToBlack();

        //yield return new WaitForSeconds(1f /fadeSpeed + .25f);
        SceneManager.LoadScene(Level4);
    }

    public void LoadToLevel5()
    {
        FadeToBlack();

        //yield return new WaitForSeconds(1f /fadeSpeed + .25f);
        SceneManager.LoadScene(Level5);
    }
}
