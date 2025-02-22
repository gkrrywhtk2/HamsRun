using UnityEngine;

public class CallDeathEvent : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
     public void DeathEvent(){

            GameManager.instance.GameOver();
    }

}
