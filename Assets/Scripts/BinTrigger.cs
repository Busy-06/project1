using UnityEngine;

public class BinTrigger : MonoBehaviour
{
    public string correctTag; 

    void OnTriggerEnter(Collider trash)
    {
    
        if (trash.tag == correctTag)
        {
            Debug.Log("GOOD JOB! Right bin!");
        }
        else
        {
            Debug.Log("WRONG BIN! You put " + trash.tag + " in the " + correctTag + " bin.");
        }

       
        Destroy(trash.gameObject);
    }
}