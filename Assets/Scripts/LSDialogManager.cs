using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LSDialogManager : MonoBehaviour
{
    public GameObject dialogUI;

    public TextAsset dialogDataFile;

    public Text dialogText;


    private int dialogIndex;

    private string[] dialogRows;

    public Button nextButton;


    private void Awake()
    {

    }
    // Start is called before the first frame update
    void Start()
    {
        ReadText(dialogDataFile);
        ShowDialogRow();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void UpdateText(string _text)
    {

        dialogText.text = _text;
    }

    public void ReadText(TextAsset _textAsset)
    {
        dialogRows = _textAsset.text.Split('\n');
    }

    public void ShowDialogRow()
    {
        for (int i = 0; i < dialogRows.Length; i++)
        {
            string[] cells = dialogRows[i].Split(',');
            if (cells[0] == "#" && int.Parse(cells[1]) == dialogIndex)
            {
                UpdateText(cells[4]);

                dialogIndex = int.Parse(cells[5]);

                nextButton.gameObject.SetActive(true);

                break;
            }
            else if (cells[0] == "END" && int.Parse(cells[1]) == dialogIndex)
            {
                dialogUI.SetActive(false);
                LSUIController.instance.FadeFromBlack();
                LSUIController.instance.fadeScreen.gameObject.SetActive(false);
            }
        }
    }

    public void OnClickNext()
    {
        ShowDialogRow();
    }

}
