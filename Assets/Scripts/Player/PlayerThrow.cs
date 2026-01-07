using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerThrow : MonoBehaviour
{
    public Transform camPos;
    // Though I dislike coupling most scripts, this feels natural
    public PlayerInteractor playerInteractor;
    Throwable attachedThrow;

    [SerializeField]
    float offset;
    [SerializeField]
    float lookSpeed;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Update()
    {
        if(attachedThrow != null)
        {
            Vector3 throwPos = camPos.transform.position + camPos.transform.TransformDirection(Vector3.forward) * offset;
            attachedThrow.gameObject.transform.position = Vector3.Lerp(attachedThrow.gameObject.transform.position, throwPos, Time.deltaTime * lookSpeed);
        }
    }

    public void AttachObject(Throwable attach)
    {
        attachedThrow = attach;
        // Safe, Throwable requires a collider
        attachedThrow.gameObject.GetComponent<Collider>().enabled = false;
        playerInteractor.enabled = false;
    }
}
