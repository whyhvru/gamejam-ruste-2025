using UnityEngine;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue/Dialogue Script")]
public class DialogueScript : ScriptableObject
{
    public DialogueLine[] dialogueLines; // Массив с линиями диалога
}
