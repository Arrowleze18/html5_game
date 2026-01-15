using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueTtigger : MonoBehaviour
{
    public Dialogue dialogue;

    public void TriggerDialogue() {
        FindObjectOfType<DialogueManager>().startDialogue(dialogue);
    }

}
