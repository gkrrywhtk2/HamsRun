using UnityEngine;
using UnityEngine.UI;

public class HamsterFrame : MonoBehaviour
{
    public Image hamsterImage;
    public int hamsterID;

    
    public void Init(int id){
        if(id == -1){
            //미사용 프레임 비활성화
            hamsterID = id;
            hamsterImage.sprite = null;
        }else{
              hamsterID = id;
            hamsterImage.sprite = GameManager.instance.hamsterManager.datas[hamsterID].idleImage;
        }


       

    }

    public void TouchFrame(){

        if(hamsterID == -1)
            return;
        //데이터 가져오기
        HamsterData data =   GameManager.instance.hamsterManager.datas[hamsterID];

        //햄스터 정보 UI 이름 변경
        GameManager.instance.hamsterManager.hamsterName.text = data.hamsterName;

        //햄스터 정보 UI 이미지 변경
        GameManager.instance.hamsterManager.selectedHamsterImage.sprite = data.idleImage;

        //선택된 햄스터ID 변경
        GameManager.instance.hamster.selectedHamsterID = hamsterID;
    }
}
