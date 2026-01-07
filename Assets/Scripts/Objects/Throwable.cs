using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Throwable : MonoBehaviour, I_Interactable
{
    [SerializeField]
    private string localDescriptionText;
    public string DescriptionText { get { return localDescriptionText; } }

    public void Interacted(GameObject caller)
    {
        PlayerThrow throwScript = caller.GetComponent<PlayerThrow>();
        if (throwScript != null)
            throwScript.AttachObject(this);
    }

    public void BroadcastDescriptionText()
    {
        // Later we'll send this through a scriptable object event system
        Debug.Log(localDescriptionText);
    }
}
