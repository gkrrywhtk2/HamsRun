using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using BackEnd;
using Unity.Mathematics;


public class GameManager : MonoBehaviour
    {
        public int coinsCounter = 0;

        public GameObject playerGameObject;
        public GameObject restartButton;
        public GameObject backGround;//일시정지 시 배경 어둡게;
        public bool isPaused = true; // 게임이 일시정지 상태인지 확인
        public Hamster hamster;
        public GameObject deathPlayerPrefab;
        public Text coinText;
        public Image[] Lifes;
        public GameObject UIobjects;//여기에 UI 오브젝트 집어넣고, 게임시작시 한 번에 활성화
        //GameSetting
        public static GameManager instance;
        public BackendManager backendManager;
        public bool isPlay;
         [Header("#ManagerConnect")]
    public ObjectPooling poolManager;//오브젝트 풀링
    public Hamster player;
      [Header("#UI Object")]
      public GameObject startButton;//게임시작 버튼
      public GameObject title;//타이틀
      public GameObject characterSelectUI;//햄스터 선택창
      public GameObject characterSelectUI_BackGround;//햄스터 선택창 백그라운드
      public GameObject gameShadow;//햄스터의 자식 오브젝트 게임 시작시 검은색 화면으로 화면 가려줌
        public GameObject backGroundAnim;//물방울 
        public GameObject ChangeSceneEffect;//햄스터 얼빡
        public GameObject characterInfoUI;//햄스터 상세 정보UI
        public GameObject pauseButtons;//일시정지 버튼 3개


        void Start()
        {
           // player = GameObject.Find("Player").GetComponent<PlayerController>();
            instance = this;
            Application.targetFrameRate = 90;
            gameShadow.gameObject.SetActive(false);
        }  
        public void StartButton(){
                 StartSetting();
        }

        public void ShowCharacterSeletedUI(){
           StartCoroutine(ShowCharacterSeletedUI_Corutine());
        }
        IEnumerator ShowCharacterSeletedUI_Corutine(){
             //타이틀 화면에서 게임시작 누르면 캐릭터 선택창으로 넘어가는 함수
              ChangeSceneEffect.gameObject.SetActive(true);
              yield return new WaitForSeconds(1);//1초 뒤 활성화
            backGroundAnim.gameObject.SetActive(true);
            characterSelectUI.gameObject.SetActive(true);
            characterSelectUI_BackGround.gameObject.SetActive(true);
           
        }
        public void RetrunMainScene(){
          StartCoroutine(RetrunMainScene_Corutine());


        }
        IEnumerator RetrunMainScene_Corutine(){
 //메인 화면으로 돌아가는 버튼, 캐릭터 선택창에서 호출

  ChangeSceneEffect.gameObject.SetActive(true);

 yield return new WaitForSeconds(1);//1초 뒤 활성화
            title.gameObject.SetActive(true);
            backGroundAnim.gameObject.SetActive(false);
             characterSelectUI.gameObject.SetActive(false);
            characterSelectUI_BackGround.gameObject.SetActive(false);
            

        }

        public void StartSetting(){
            StartCoroutine(CorutineStartSetting());
        
        }
        IEnumerator CorutineStartSetting(){
            ChangeSceneEffect.gameObject.SetActive(true);
            yield return new WaitForSeconds(1);
              UIobjects.gameObject.SetActive(true);
            backGroundAnim.gameObject.SetActive(false);
            startButton.gameObject.SetActive(false);
            player.life = 3;
            player.LifeCheak();
            isPaused = false;
            characterSelectUI.gameObject.SetActive(false);
            title.gameObject.SetActive(false);
        }
       

        public void ReStart(){
            SceneManager.LoadScene(0);
            Time.timeScale = 1;
            restartButton.gameObject.SetActive(false);
        }
        public void GameOver(){
            restartButton.gameObject.SetActive(true);
            Time.timeScale = 0; // 게임 시간 정지
            backGround.gameObject.SetActive(true);
            isPaused = true;
        }

        public void ShowCharacterInfo(){
            characterInfoUI.gameObject.SetActive(true);

        }

        public void HideCharacterInfo(){
              characterInfoUI.gameObject.SetActive(false);
        }

        public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {

        Time.timeScale = 0; // 게임 시간 정지
        backGround.gameObject.SetActive(true);
        isPaused = true;
        pauseButtons.gameObject.SetActive(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1; // 게임 시간 재개
        backGround.gameObject.SetActive(false);
        pauseButtons.gameObject.SetActive(false);
        isPaused = false;
    }

    public void ReturnTitle(){
        StartCoroutine(CorutineReturnTitle());
    }
    IEnumerator CorutineReturnTitle(){
        ChangeSceneEffect.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(1); 
         ReStart();
    }


    


    
}



