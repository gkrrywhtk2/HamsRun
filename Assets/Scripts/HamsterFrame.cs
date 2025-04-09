using UnityEngine;
using UnityEngine.UI;

public class HamsterFrame : MonoBehaviour
{
    public Image hamsterImage;
    public int hamsterID;
    public GameObject lockBackGround;
    public bool isAqauire;
    HamsterManager hamsterManager;
  


  public void Init(int id, bool isAqauire){
        hamsterManager = GameManager.instance.hamsterManager;
        if(id == -1){
            //미사용 프레임 비활성화
            hamsterID = id;
            hamsterImage.sprite = null;
            lockBackGround.gameObject.SetActive(false);
        }else{
            hamsterID = id;
            hamsterImage.sprite = hamsterManager.datas[hamsterID].idleImage;
            lockBackGround.SetActive(!isAqauire);
            this.isAqauire = isAqauire;
        }


       

    }

    public void TouchFrame(){
         hamsterManager = GameManager.instance.hamsterManager;
        if(hamsterID == -1)
            return;
        //데이터 가져오기
        HamsterData data =   GameManager.instance.hamsterManager.datas[hamsterID];

        //햄스터 정보 UI 이름 변경
        hamsterManager.hamsterName.text = data.hamsterName;

        //햄스터 정보 UI 이미지 변경
        hamsterManager.selectedHamsterImage.sprite = data.idleImage;
        hamsterManager.selectedIndex = hamsterID;

        if(isAqauire){
            //해당 햄스터를 보유했다면
             //선택된 햄스터ID 변경
        GameManager.instance.hamster.selectedHamsterID = hamsterID;
        
        }
        GameManager.instance.playButton.SetActive(isAqauire);
        GameManager.instance.buyButton.SetActive(!isAqauire);

       
    }
}
