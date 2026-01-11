using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fruit : MonoBehaviour, I_Interactable
{
    [SerializeField]
    private Sprite[] possibleFruits;
    [SerializeField]
    private Sprite[] dryFruits;
    [SerializeField]
    private string localDescriptionText;
    public string DescriptionText { get { return localDescriptionText; } }
    public void Interacted(GameObject caller = null)
    {
        // CALL EVENT DECREASING NUMBER OF FRUITS - STORY SYSTEM?
        // CHANGE TO DEHYDRATED SPRITE
    }

    public void BroadcastDescriptionText()
    {
        // Later we'll send this through a scriptable object event system
        Debug.Log(localDescriptionText);
    }

    // Start is called before the first frame update
    void Start()
    {
        // MAKE RANDOM SPRITE
        // ASSIGN DEHYDRATED SPRITE TOO
    }
}
