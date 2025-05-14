using UnityEngine;

public class Repostiton : MonoBehaviour
{

    public enum item{platform, background};
    public item thisOject;

    private void OnTriggerExit2D(Collider2D collison) 
    {
        if (!enabled) return; // 비활성화된 경우 즉시 리턴

        if(GameManager.instance.isPaused == true)
            return;//일시중지라면 리턴, 리셋을 위함

        if(!collison.CompareTag("Area"))
            return;    

            switch(thisOject)
            {
                case item.platform:
                GameManager.instance.mapManager.BasicMapSetting();
                break;

                case item.background:
                transform.Translate(Vector3.right * 448);
                break;
            }
            
    }
}
