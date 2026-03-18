using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    public int energyCollected;

    public string levelToLoad;

    public float waitToRespawn;

    public Transform startPlace;

    private void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        AudioManager.instance.Playbgm();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ResawnPlayer()
    {
        StartCoroutine(RespawnCo());
    }

    private IEnumerator RespawnCo()
    {

        PlayController.instance.gameObject.SetActive(false);
        //AudioManager.instance.PlaySFX(8);

        yield return new WaitForSeconds(waitToRespawn - (1f / UIController.instance.fadeSpeed));

        UIController.instance.FadeToBlack();

        yield return new WaitForSeconds((1f / UIController.instance.fadeSpeed) + .2f);

        UIController.instance.FadeFromBlack();

        PlayController.instance.gameObject.SetActive(true);

        PlayController.instance.transform.position = startPlace.transform.position;
    }

    public void EndLevel()
    {
        StartCoroutine(EndlevelCo());
    }

    public IEnumerator EndlevelCo()
    {
        PlayController.instance.stopImput = true;

        CameraController.instance.stopFollow = true;

        yield return new WaitForSeconds(0.5f);

        UIController.instance.FadeToBlack();

        yield return new WaitForSeconds((1f / UIController.instance.fadeSpeed) + .3f);

        PlayerPrefs.SetInt(SceneManager.GetActiveScene().name + "_unlocked", 1);
        PlayerPrefs.SetString("CurrentLevel", SceneManager.GetActiveScene().name);

        if (PlayerPrefs.HasKey(SceneManager.GetActiveScene().name + "_energy"))
        {
            if (energyCollected > PlayerPrefs.GetInt(SceneManager.GetActiveScene().name + "_energy"))
            {
                PlayerPrefs.SetInt(SceneManager.GetActiveScene().name + "_energy", energyCollected);
            }
        }
        else
        {
            PlayerPrefs.SetInt(SceneManager.GetActiveScene().name + "_energy", energyCollected);
        }

        SceneManager.LoadScene(levelToLoad);
    }
}
