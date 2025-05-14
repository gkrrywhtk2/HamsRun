using UnityEngine;

public class Repostiton_BackGround : MonoBehaviour
{

    public enum item{background};

    public item thisOject;

    private void OnTriggerExit2D(Collider2D collison) 
    {
        if(GameManager.instance.isPaused == true)
            return;//일시중지라면 리턴, 리셋을 위함

            if(!collison.CompareTag("Area"))
                return;    

            switch(thisOject)
            {
                case item.background:
                GameManager.instance.mapManager.BackGroundSetting();
                break;
            }
            
    }
}
