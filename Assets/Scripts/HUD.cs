using UnityEngine;
using TMPro;
using Platformer;

public class HUD : MonoBehaviour
{
     public enum InfoType {Coin, Speed}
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
                case InfoType.Speed:
            thisText.text = GameManager.instance.hamster.jump.moveSpeed.ToString();
                break;
      
        }
    }
}
