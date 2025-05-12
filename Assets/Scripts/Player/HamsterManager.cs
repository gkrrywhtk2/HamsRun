
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HamsterManager : MonoBehaviour
{
    [Header("햄스터 데이터 및 선택 정보")]
    public HamsterData[] datas;                 // 모든 햄스터 데이터
    public List<int> allHamsters = new List<int>(); // 보유 여부와 무관한 전체 ID 리스트
    public int selectedIndex;                  // 현재 선택된 햄스터 인덱스

    [Header("햄스터 UI 요소")]
    public HamsterFrame[] hamsterFrames;       // 햄스터 선택 UI 프레임
    public TMP_Text hamsterName;               // 선택된 햄스터 이름 출력
    public Image selectedHamsterImage;         // 선택된 햄스터 이미지 출력

    [Header("버튼 오브젝트")]
    public GameObject purChaseButton;          // 구매 버튼 오브젝트
    public GameObject playButton;              // 플레이 버튼 오브젝트

    [Header("애니메이션")]
    public Animator seedAnim;                  // 씨앗 부족 시 애니메이션

    [Header("백엔드 매니저 참조")]
    public BackendManager backendManager;      // 백엔드 매니저 참조


    private void Awake()
    {
        Init();
    }
    private void Init()
    {
        selectedIndex = 0;
        //모든 햄스터를 리스트에 추가(임시)
        for(int i = 0; i < datas.Length; i++){
            allHamsters.Add(i); //모든 햄스터 리스트에 저장
        }
    }
    public void GetHamsterList()
    {

        //모든 프레임 초기화
        for(int k = 0; k < hamsterFrames.Length; k++)
        {
            hamsterFrames[k].Init(-1, true);
        }

        //보유 햄스터 연출
        for(int i = 0; i < allHamsters.Count; i++){
            hamsterFrames[i].Init(allHamsters[i], backendManager.s_ownedHamsterList[i]);
        }

        //현재 선택된 햄스터가 해금되어있다면 플레이 버튼 활성화
        playButton.SetActive(backendManager.s_ownedHamsterList[selectedIndex]);
        //현재 선택된 햄스터가 해금되어있다면 구매 버튼 비활성화
        purChaseButton.SetActive(!backendManager.s_ownedHamsterList[selectedIndex]);
    }
    public void PurchaseButton()
    {
        const int HamsterCost = 100;//햄스터의 가격은 100

        if(backendManager.s_coin < HamsterCost)
        {
            seedAnim.SetTrigger("Show");//재화 부족 애니메이션 호출
        } 
        else
        {
            backendManager.s_coin -= HamsterCost;//재화 차감
            backendManager.s_ownedHamsterList[selectedIndex] = true;
            GetHamsterList();//UI 세팅
            GameManager.instance.hamster.selectedHamsterID = selectedIndex;
            //이후 서버로 데이터 보낼 필요 있음
        }
    }
}

