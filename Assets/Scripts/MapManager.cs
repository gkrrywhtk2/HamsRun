using UnityEngine;

public class MapManager : MonoBehaviour
{ 
    int mapIndex = 1; // 현재까지 생성된 맵의 순번
    int backGroundIndex = 1;
    public MapPooling mapPooling;


    public void BasicMapSetting()
    {
        // 맵 오브젝트 세팅
        int mapNumber = Random.Range(1, GameManager.instance.mapPooling.prefabs.Length);//0번은 BasicMapTile
        Transform mapTile = GameManager.instance.mapPooling.Get(mapNumber).GetComponent<Transform>();
        int mapsXpos = 85 + (mapIndex - 1) * 145;
        mapTile.position = new Vector3(mapsXpos, 1.8f, 0);
        mapIndex++;

        //햄스터 이동 속도 증가
        GameManager.instance.player.jump.SpeedUp();
    }

    public void FirstMapSetting()
    {
        // 최초 맵 세팅
      
        mapIndex = 1;
        DisableAllChildren(mapPooling.transform); // mapPooling의 자식들을 비활성화
        Transform firstMapTile = GameManager.instance.mapPooling.Get(0).GetComponent<Transform>();
        firstMapTile.position = new Vector3(50, 1.8f , 0);

    }

    void DisableAllChildren(Transform parent)
    {
        foreach (Transform child in parent)
        {
            child.gameObject.SetActive(false);
        }
    }
    public void BackGroundSetting(){
       // 맵 오브젝트 세팅
        int BackNumber = 1;
        Transform backGround = GameManager.instance.poolManager.Get(BackNumber).GetComponent<Transform>();
        int mapsXpos = backGroundIndex * 224;
        backGround.position = new Vector3(mapsXpos, 0, 0);
        backGroundIndex++;

    }
      public void FirstBackroundSetting()
    {
        // 최초 맵 세팅

        backGroundIndex = 1;
        DisableAllChildren(GameManager.instance.poolManager.transform); // mapPooling의 자식들을 비활성화
        Transform firstBackGround = GameManager.instance.poolManager.Get(1).GetComponent<Transform>();
        firstBackGround.position = new Vector3(0,0 , 0);
    }
    

    
}
