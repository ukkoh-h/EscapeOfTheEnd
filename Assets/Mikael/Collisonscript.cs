using UnityEngine;

public class Collisonscript : MonoBehaviour
{
    private Player_movement parentMovement;

    private void Start()
    {
       
        parentMovement = GetComponentInParent<Player_movement>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (parentMovement != null)
        {
            
            parentMovement.OnCollisionEnter(collision);
        }
    }
}
