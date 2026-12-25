using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public List<Dialogue> dialogues;

    Queue<Dialogue> theDialogue;

    void Start()
    {
    }


    public void TriggerDialogue()
    {

        // Debug.Log(InputManager.instance.GetCurrentActionMapName());

        DialogueManager.instance.ListToQueue(dialogues, ref theDialogue);

        DialogueManager.instance.InvokeOnStartDialogue(theDialogue);

    }


}
