using System.Linq.Expressions;
using UnityEngine;

public class Repostiton : MonoBehaviour
{

    public enum item{platform, background};

    public item thisOject;

private void OnTriggerExit2D(Collider2D collison) {
         if(!collison.CompareTag("Area"))
             return;    

        switch(thisOject){
            case item.platform:
              transform.Translate(Vector3.right * 140);
            break;

            case item.background:
             transform.Translate(Vector3.right * 375);
            break;
        }
        
}
}
