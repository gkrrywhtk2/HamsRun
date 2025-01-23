using UnityEngine;
using TMPro;
using Platformer;

public class HUD : MonoBehaviour
{
     public enum InfoType {Coin}
    public InfoType type;


    private TMP_Text thisText;


    private void Awake()
    {
        thisText = GetComponent<TMP_Text>();
    }

    private void Start()
    {

    }
    private void LateUpdate()
    {
        switch (type)
        {
            case InfoType.Coin:
            thisText.text = GameManager.instance.coinsCounter.ToString();
                break;
      
        }
    }
}
