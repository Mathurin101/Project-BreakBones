using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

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


    InputAction ClickAction;
    Dialogue CurrentDialogue;

    private int lineIndex = 0;

    void OnDisable() => OnStartDialogue = null;

    void Awake()
    {
        if (!instance)
        {
            instance = this;

            ClickAction = InputManager.instance.GetAction("Dialogue", "InteractionClick");
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnStartDialogue += StartDialogue;
        //ClickAction.performed += ShowFullDialogue;

    }

    // Update is called once per frame
    void Update()
    {
        //if (ClickAction.WasCompletedThisFrame())
        //{
        //    //if (lineIndex ==)
        //    //{
        //    StopAllCoroutines();
        //    dialogueText.text = CurrentDialogue.lines[lineIndex];
        //    //}
        //}
    }

    void StartDialogue(Queue<Dialogue> startDialogue)
    {
        StartCoroutine(TypeDialogue(startDialogue));
    }

    IEnumerator TypeDialogue(Queue<Dialogue> startDialogue)
    {

        for (int i = 0; i < startDialogue.Count;)
        {
            CurrentDialogue = startDialogue.Dequeue();
            dialogueText.text = string.Empty;

            foreach (char CurrentChar in CurrentDialogue.lines[lineIndex].ToCharArray())
            {
                nameText.text = CurrentDialogue.name;
                dialogueText.text += CurrentChar;
                yield return new WaitForSeconds(CurrentDialogue.textSpeed);
            }
        }

        /*
        foreach (Dialogue CurrentDialouge in startDialogue)
        {
            
            foreach (char CurrentChar in CurrentDialouge.lines[lineIndex].ToCharArray())
            {
                nameText.text = CurrentDialouge.name;
                dialogueText.text += CurrentChar;
                yield return new WaitForSeconds(CurrentDialouge.textSpeed);
            }
        }
        startDialogue.Clear();
    */

    }

    public void InvokeOnStartDialogue(Queue<Dialogue> startDialogue)
    {
        OnStartDialogue?.Invoke(startDialogue);
    }

    //void ShowFullDialogue(InputAction.CallbackContext context)
    //{
    //    StopAllCoroutines();
    //dialogueText.text = string.Empty;
    //    dialogueText.text = CurrentDialogue.lines[lineIndex];
    //}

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