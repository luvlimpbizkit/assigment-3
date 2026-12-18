using UnityEngine;

public class MoveOnTouch : MonoBehaviour
{
    private bool isAttached = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("enter");
        
        if (!isAttached && other.CompareTag("Player"))
        {
            Debug.Log("player");

            Transform carryPoint = other.transform.Find("CarryPoint");

            if (carryPoint != null)
            {
                isAttached = true;

                Debug.Log("attach");

                // Parent to CarryPoint and snap to its position/rotation
                transform.SetParent(carryPoint);
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;

                // Stop physics/gravity if a Rigidbody is present
                if (TryGetComponent<Rigidbody>(out Rigidbody rb))
                {
                    rb.isKinematic = true;
                }

       

                foreach (Collider col in GetComponentsInChildren<Collider>())
                {
                    col.enabled = false;
                }

            }
            else
            {
                Debug.LogWarning("CarryPoint child not found on Player!");
            }
        }
    }
}