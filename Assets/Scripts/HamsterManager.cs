
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HamsterManager : MonoBehaviour
{
    public HamsterData[] datas;//모든 햄스터 데이터
    public List<int> allHamsters = new List<int>();//모든 햄스터 리스트
    public HamsterFrame[] hamsterFrames;//햄스터 선택 버튼
    public List<bool> ownedHamsterList = new List<bool>();


    //보유 햄스터 UI

    public TMP_Text hamsterName;
    public Image selectedHamsterImage;


    private void Awake()
    {
        GetOwnedHamsterList();
        //모든 햄스터를 리스트에 추가(임시)
        for(int i = 0; i < datas.Length; i++){
            allHamsters.Add(i); //
        }

    }

    public void GetHamsterList(){

        //모든 프레임 초기화
        for(int k = 0; k < hamsterFrames.Length; k++){
            hamsterFrames[k].Init(-1, true);
        }
        //보유 햄스터 연출
        for(int i = 0; i < allHamsters.Count; i++){
            hamsterFrames[i].Init(allHamsters[i], ownedHamsterList[i]);
        }
    }
    public void GetOwnedHamsterList(){
        //서버로부터 보유한 햄스터를 bool 리스트로 받아온다.
        ownedHamsterList.Add(true);
        ownedHamsterList.Add(false);
        ownedHamsterList.Add(false);
        ownedHamsterList.Add(false);
        ownedHamsterList.Add(false);
        ownedHamsterList.Add(false);
        ownedHamsterList.Add(false);
        ownedHamsterList.Add(false);
        ownedHamsterList.Add(false);
        ownedHamsterList.Add(false);
        ownedHamsterList.Add(false);
    }


}

