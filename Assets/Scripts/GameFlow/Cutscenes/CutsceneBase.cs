using System.Collections;
using UnityEngine;

public abstract class CutsceneBase : MonoBehaviour
{
    public abstract IEnumerator PlayCutscene();
}
