using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;


public class GameManager : MonoBehaviour
    {
        public static GameManager instance;

        [Header("카메라 & 플레이어")]
        public Camera mainCamera;
        public GameObject playerGameObject;
        public Hamster hamster;
        public GameObject deathPlayerPrefab;

        [Header("💰 게임 진행 상태")]
        public int seedCounter = 0;
        public bool isPaused = true; // 게임이 일시정지 상태인지 확인
        public bool isPlay;

        [Header("#ManagerConnect")]
        public BackendManager backendManager;
        public BackGroundObjectManager backGroundObjectManager;
        public HamsterManager hamsterManager;//햄스터 데이터 관리
        public UIManager uiManager;
        
        [Header("#Polling")]
        public backgroundPolling backgroundPolling;
        public ObjectPooling poolManager;//오브젝트 풀링
        public MapPooling mapPooling;//맵 풀링
        public MapManager mapManager;//맵 관리

        [Header("UI 요소")]
        public GameObject restartButton;
        public GameObject backGround;//일시정지 시 배경 어둡게;
        public Text coinText;
        public Image[] Lifes;
        public GameObject UIobjects;//여기에 UI 오브젝트 집어넣고, 게임시작시 한 번에 활성화
        public GameObject startButton;//게임시작 버튼
        public GameObject title;//타이틀
        public GameObject logo;//햄스런 로고
        public GameObject characterSelectUI;//햄스터 선택창
        public GameObject characterSelectUI_BackGround;//햄스터 선택창 백그라운드
        public GameObject gameShadow;//햄스터의 자식 오브젝트 게임 시작시 검은색 화면으로 화면 가려줌
        public GameObject backGroundAnim;//물방울 
        public GameObject ChangeSceneEffect;//햄스터 얼빡
        public GameObject characterInfoUI;//햄스터 상세 정보UI
        public GameObject pauseButtons;//일시정지 버튼 3개
        public GameObject resumeButton;//계속 이어가기 버튼
        public GameObject playButton;//게임 시작 버튼
        public GameObject buyButton;//햄스터 구매 버튼
        public GameOverUI gameoverUI;//게임 오버 UI 창
        public GameObject titleTexts;//타이틀 텍스트 오브젝트들 
        public TMP_Text GID_Text;
        public Account account_UI;
        public Tutorial tutorial_UI;

        [Header("기타 참조")]
        private bool isSetting = false; // 코루틴 실행 여부 확인 변수

    void Start()
    {
        Application.targetFrameRate = 90;
        gameShadow.gameObject.SetActive(false);
        hamster.GetComponent<Rigidbody2D>().gravityScale = 0;
        AudioManager.Instance.PlayBgm(true);  
    }

    void Awake()
    {
        instance = this;
         Debug.Log("GameManager Awake 실행됨");
    }

    public void StartButton()
    {
        if (isSetting) return; // 이미 실행 중이면 중복 실행 방지

        isSetting = true; // 실행 중 플래그 설정
        AudioManager.Instance.PlaySfx(AudioManager.Sfx.button); // 버튼 클릭 사운드
        StartCoroutine(CorutineStartSetting());
    }

    IEnumerator CorutineStartSetting()
    {

        Time.timeScale = 1;
        gameoverUI.gameObject.SetActive(false);
        hamster.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;//낙하 방지 해제
        hamster.GetComponent<Rigidbody2D>().gravityScale = 0;
        ChangeSceneEffect.gameObject.SetActive(true);

        yield return new WaitForSeconds(0.5f);
        AudioManager.Instance.PlayBgm(true); // 배경음
        mainCamera.transform.position = new Vector3(0, 0, -10 ); //카메라 재설정

        mapManager.FirstMapSetting();
        mapManager.FirstBackroundSetting();

        //UI 설정
        UIobjects.gameObject.SetActive(true);
        backGroundAnim.gameObject.SetActive(false);
        startButton.gameObject.SetActive(false);
        characterSelectUI.gameObject.SetActive(false);
        title.gameObject.SetActive(false);// 타이틀 비활성화
        backGroundObjectManager.CreateCloud(); // 구름 오브젝트 생성
        pauseButtons.gameObject.SetActive(false);
        backGround.gameObject.SetActive(false); // 어두운 배경 해제

        // 초기 데이터 세팅
        isPlay = true;
        isPaused = false;
        hamster.HamsterFirstSetting();
        seedCounter = 0;

        //튜토리얼 분기
        if(IsFirstPlay())
        {
            tutorial_UI.Init();
        }

        isSetting = false; // 코루틴이 종료되었으므로 다시 실행 가능
    }


        public void ShowCharacterSeletedUI()
        {
            AudioManager.Instance.PlaySfx(AudioManager.Sfx.button);//버튼클릭
            StartCoroutine(ShowCharacterSeletedUI_Corutine());
        }
        IEnumerator ShowCharacterSeletedUI_Corutine()
        {
             //타이틀 화면에서 게임시작 누르면 캐릭터 선택창으로 넘어가는 함수
            ChangeSceneEffect.gameObject.SetActive(true);
            yield return new WaitForSeconds(1);//1초 뒤 활성화

            instance.hamsterManager.GetHamsterList();//보유 햄스터에 따른 프레임 초기화
            backGroundAnim.gameObject.SetActive(true);
            characterSelectUI.gameObject.SetActive(true);
            characterSelectUI_BackGround.gameObject.SetActive(true);
        }

        public void RetrunMainScene()
        {
            AudioManager.Instance.PlaySfx(AudioManager.Sfx.button);//버튼클릭
            StartCoroutine(RetrunMainScene_Corutine());    
        }

        IEnumerator RetrunMainScene_Corutine()
        {
        //메인 화면으로 돌아가는 버튼, 캐릭터 선택창에서 호출
        ChangeSceneEffect.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(1);
        title.gameObject.SetActive(true);
        backGroundAnim.gameObject.SetActive(false);
        characterSelectUI.gameObject.SetActive(false);
        characterSelectUI_BackGround.gameObject.SetActive(false);
        pauseButtons.SetActive(false);//일시정시 버튼 비활성화
        hamster.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;//낙하 방지용
        Time.timeScale = 1;
        }

        public void ReStart()
        {
            SceneManager.LoadScene(0);
            Time.timeScale = 1;
            restartButton.gameObject.SetActive(false);
        }

        public void GameOver()
        {
        backGroundObjectManager.StopCloudCreation();//구름 오브젝트 생성 중지
        AudioManager.Instance.PlaySfx(AudioManager.Sfx.gameOver);
        Time.timeScale = 0; // 게임 시간 정지
        gameoverUI.gameObject.SetActive(true);
        isPaused = true;
        isPlay = false;   
        // 점수 UI 표시
        gameoverUI.ShowFinalScore(seedCounter, hamster.totalComboCount, hamster.maxComboCount, hamster.distance);
}

        public void ShowCharacterInfo()
        {
            characterInfoUI.gameObject.SetActive(true);
            AudioManager.Instance.PlaySfx(AudioManager.Sfx.button);
        }

        public void HideCharacterInfo()
        {
            characterInfoUI.gameObject.SetActive(false);
            AudioManager.Instance.PlaySfx(AudioManager.Sfx.button);
        }

        public void TogglePause()
        {
            if(hamster.life <= 0)
                return;//사망시 정지 금지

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
        backGroundObjectManager.StopCloudCreation();//구름 오브젝트 생성 중지
        backGround.gameObject.SetActive(true);
        isPaused = true;
        pauseButtons.gameObject.SetActive(true);
        AudioManager.Instance.PauseBgm(true);//사운드 일시정지, 시간에 적용이 되나 테스트 필요
    }

    public void ResumeGame()
    {
        Time.timeScale = 1; // 게임 시간 재개
        backGroundObjectManager.CreateCloud();//구름 오브젝트 생성
        AudioManager.Instance.PlaySfx(AudioManager.Sfx.button);
        backGround.gameObject.SetActive(false);
        pauseButtons.gameObject.SetActive(false);
        isPaused = false;
        AudioManager.Instance.PauseBgm(false);//false is play
    }

    public void ReturnTitle()
    {
        StartCoroutine(CorutineReturnTitle());
    }
    IEnumerator CorutineReturnTitle()
    {
        backGroundObjectManager.StopCloudCreation();//구름 오브젝트 생성
        AudioManager.Instance.PlaySfx(AudioManager.Sfx.button);
        yield return new WaitForSecondsRealtime(0); 
        RetrunMainScene();
    }

    public void Show_Account_UI()
    {
        account_UI.gameObject.SetActive(true);
        account_UI.Init();
    }
    public void Hide_Account_UI()
    {
        Time.timeScale = 1;//애니메이션 재생
        account_UI.gameObject.SetActive(false);
    }    
    private bool IsFirstPlay()
    {
        return backendManager.s_bestScore <= 0;
    }
}



