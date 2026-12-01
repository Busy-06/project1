using UnityEngine;

public class TrashGrabber : MonoBehaviour
{
    private GameObject heldItem;

    void Update()
    {
        Ray centerRay = new Ray(transform.position, transform.forward);

        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;
            if (Physics.Raycast(centerRay, out hit, 3f) && hit.rigidbody != null)
            {
                heldItem = hit.collider.gameObject;
                heldItem.GetComponent<Rigidbody>().useGravity = false;
            }
        }

        if (Input.GetMouseButton(0) && heldItem != null)
        {
            heldItem.transform.position = centerRay.GetPoint(1.5f);
        }

        if (Input.GetMouseButtonUp(0) && heldItem != null)
        {
            heldItem.GetComponent<Rigidbody>().useGravity = true;
            heldItem = null;
        }
    }
}