using UnityEngine;
using TMPro;
using Platformer;

public class HUD : MonoBehaviour
{
     public enum InfoType {Coin, Speed, distanceRun, Seed, GetSeed}
    public InfoType type;
    public Hamster hamster;
    private Transform hamsterVec;


    private TMP_Text thisText;


    private void Awake()
    {
        thisText = GetComponent<TMP_Text>();
        hamster = FindAnyObjectByType<Hamster>();
        hamsterVec = hamster.GetComponent<Transform>();
        
    }

    private void Start()
    {

    }
    private void LateUpdate()
    {
        switch (type)
        {
            case InfoType.Coin:
              //thisText.text = GameManager.instance.coinsCounter.ToString();
                break;
                case InfoType.Speed:
            thisText.text = GameManager.instance.hamster.jump.moveSpeed.ToString();
                break;
              case InfoType.distanceRun:
              int offset = 7;//햄스터 초기위치값 보정
              int distance = Mathf.FloorToInt(hamsterVec.transform.position.x)+ offset; // 자연수 변환
              thisText.text = string.Format("{0:N0}M", distance); // 쉼표 추가 및 M 붙이기
                  break;
               case InfoType.Seed:
             
              int count = GameManager.instance.seedCounter; // 자연수 변환
              thisText.text = string.Format("{0:N0}", count); // 쉼표 추가 및  붙이기
                  break;
                 case InfoType.GetSeed:
             
              int seedCount = GameManager.instance.backendManager.s_coin; // 자연수 변환
              thisText.text = seedCount.ToString(); // 쉼표 추가 및  붙이기
                  break;

        }
    }
}
