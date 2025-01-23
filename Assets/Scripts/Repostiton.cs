using UnityEngine;

public class Repostiton : MonoBehaviour
{

private void OnTriggerExit2D(Collider2D collison) {
         if(!collison.CompareTag("Area"))
             return;    

        transform.Translate(Vector3.right * 70);
}
}
