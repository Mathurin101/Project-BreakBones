using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;

    public delegate void StartDialogueEventHandler(Queue<Dialogue> startDialogue);
    public event StartDialogueEventHandler OnStartDialogue;

    [Header("Text")]
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text dialogueText;

    [Header("GameObject")]
    [SerializeField] GameObject dialoguePanel;

    [Header("MISC")]
    [SerializeField] Button TheNextButton;


    //InputAction ClickAction;
    Queue<Dialogue> mainDialogue = new();
    Dialogue currentDialogue;

    private int lineIndex = 0;

    void OnDisable() => OnStartDialogue = null;

    void Awake()
    {
        if (!instance)
        {
            instance = this;

            //ClickAction = InputManager.instance.GetAction("Interact");
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnStartDialogue += StartDialogue;
        // ClickAction.performed += clicked;
        TheNextButton.onClick.AddListener(ContinueDialogue);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void StartDialogue(Queue<Dialogue> startDialogue)
    {
        ResetDisplayText();
        lineIndex = 0;
        mainDialogue = startDialogue;

        currentDialogue = mainDialogue.Dequeue();

        StartCoroutine(TypeDialogue());
    }

    IEnumerator TypeDialogue()
    {
        ResetDisplayText();

        nameText.text = currentDialogue.name;
        foreach (char CurrentChar in currentDialogue.lines[lineIndex].ToCharArray())
        {
            //continue to get the rest of the characters
            dialogueText.text += CurrentChar;

            yield return new WaitForSeconds(currentDialogue.textSpeed);
        }
    }

    public void ContinueDialogue()
    {
        string Text = dialogueText.GetParsedText();

        //if the text display shows the full text in the current line 
        if (Text == currentDialogue.lines[lineIndex])
        {
            //get the next line
            NextLine();
        }
        //if it doesn't display the full text in the current line 
        else if (Text != currentDialogue.lines[lineIndex])
        {
            ShowFullDialogue();
        }
    }

    void NextLine()
    {
        if (lineIndex < currentDialogue.lines.Length - 1)
        {
            //get next line
            lineIndex++;

            ResetDisplayText();

            //start new text
            StartCoroutine(TypeDialogue());
        }
        else
        {
            GetNextDialogue();
        }
    }

    public void InvokeOnStartDialogue(Queue<Dialogue> startDialogue)
    {
        OnStartDialogue?.Invoke(startDialogue);
    }

    void ShowFullDialogue()
    {
        StopAllCoroutines();
        dialogueText.text = string.Empty;
        dialogueText.text = currentDialogue.lines[lineIndex];
    }

    void ResetDisplayText()
    {
        nameText.text = string.Empty;
        dialogueText.text = string.Empty;
    }

    void GetNextDialogue()
    {
        if (mainDialogue.Count == 0)
        {
            Debug.Log("No more dialogue for now...");
            return;
        }
        currentDialogue = mainDialogue.Dequeue();

        //stops any other coroutines running in the background
        StopAllCoroutines();

        lineIndex = 0;

        //start new Dialogue
        StartCoroutine(TypeDialogue());
    }

    public void ListToQueue(List<Dialogue> list, ref Queue<Dialogue> queue)
    {
        queue = new Queue<Dialogue>();
        for (int i = 0; i < list.Count; i++)
        {
            queue.Enqueue(list[i]);
        }
    }
}

[System.Serializable]
public class Dialogue
{
    public string name;

    [TextArea(1, 3)]
    public string[] lines;

    public float textSpeed;
}