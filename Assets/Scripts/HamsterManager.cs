
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HamsterManager : MonoBehaviour
{
    public HamsterData[] datas;//모든 햄스터 데이터
    public List<int> allHamsters = new List<int>();//모든 햄스터 리스트
    public HamsterFrame[] hamsterFrames;//햄스터 선택 버튼
    //public List<bool> ownedHamsterList = new List<bool>();
    public Animator seedAnim;
    public int selectedIndex;//선택된 햄스터의 인덱스 햄스터 구매 버튼과 연동하여 해금하기 위함


    //보유 햄스터 UI

    public TMP_Text hamsterName;
    public Image selectedHamsterImage;

    //backendManger
    public BackendManager backendManager;

    //buttons
    public GameObject purChaseButton;
    public GameObject playButton;


    private void Awake()
    {

        selectedIndex = 0;
        //모든 햄스터를 리스트에 추가(임시)
        for(int i = 0; i < datas.Length; i++){
            allHamsters.Add(i); //모든 햄스터 리스트에 저장
        }

    }


  public void GetHamsterList(){

        //모든 프레임 초기화
        for(int k = 0; k < hamsterFrames.Length; k++){
            hamsterFrames[k].Init(-1, true);
        }
        //보유 햄스터 연출
        for(int i = 0; i < allHamsters.Count; i++){
            hamsterFrames[i].Init(allHamsters[i], backendManager.s_ownedHamsterList[i]);
        }
        playButton.SetActive(backendManager.s_ownedHamsterList[selectedIndex]);//현재 선택된 햄스터가 해금되어있다면 플레이 버튼 활성화
        purChaseButton.SetActive(!backendManager.s_ownedHamsterList[selectedIndex]);//현재 선택된 햄스터가 해금되어있다면 구매 버튼 비활성화
    }
   
    public void PurchaseButton(){
        int nowSeed = backendManager.s_coin;
        if(nowSeed < 100){
            seedAnim.SetTrigger("Show");//재화 부족 애니메이션 호출
        }else{
            backendManager.s_coin -= 100;//재화 차감
            backendManager.s_ownedHamsterList[selectedIndex] = true;
            GetHamsterList();//UI 세팅
            GameManager.instance.hamster.selectedHamsterID = selectedIndex;
            //이후 서버로 데이터 보낼 필요 있음
        }
    }


}

