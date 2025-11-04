using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;

public class ScriptSht : MonoBehaviour
{
    [SerializeField] private List<Dialog> dialogues = new List<Dialog>();
    [SerializeField] private TextMeshProUGUI textArea;
    [SerializeField] private TextMeshProUGUI charachterName;
    [SerializeField] private Button nextButton;
    [SerializeField] private int dialogueIndex = 0;

    public void startDialogue()
    {
        dialogueIndex = (dialogueIndex == dialogues.Count - 1) ? 0 : dialogueIndex + 1;
        Debug.Log($"{dialogueIndex}");
        textArea.text = "";
        charachterName.text = dialogues[dialogueIndex].userName;
        StartCoroutine(DialogueAnim());
    }

    IEnumerator DialogueAnim()
    {
        nextButton.interactable = false;
        foreach (char c in dialogues[dialogueIndex].text)
        {
            textArea.text += c;
            yield return new WaitForSeconds(0.03f);
        }
        nextButton.interactable = true;
    }
}

[System.Serializable]
public class Dialog
{
    [SerializeField] public string userName;
    [SerializeField] public string text;
}
