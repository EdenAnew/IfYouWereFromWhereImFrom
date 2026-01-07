using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface I_Interactable
{
    string DescriptionText { get; }
    void Interacted(GameObject caller = null);
    void BroadcastDescriptionText();
}
