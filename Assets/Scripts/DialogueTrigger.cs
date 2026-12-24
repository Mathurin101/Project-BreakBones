using System.Collections.Generic;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    Queue<Dialogue> theDialogue;
    public List<Dialogue> dialogues;

    void Start()
    {
    }


    public void TriggerDialogue()
    {
        InputManager.instance.SwitchActionMapName("Dialogue");

        DialogueManager.instance.ListToQueue(dialogues, ref theDialogue);

        DialogueManager.instance.InvokeOnStartDialogue(theDialogue);
        // DialogueManager.instance.OnStartDialogue?.Invoke(theDialogue);
    }
}
