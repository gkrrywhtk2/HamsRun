using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;


public class GameManager : MonoBehaviour
    {
        public Camera mainCamera;
        public int seedCounter = 0;

        public GameObject playerGameObject;
        public GameObject restartButton;
        public GameObject backGround;//일시정지 시 배경 어둡게;
        public bool isPaused = true; // 게임이 일시정지 상태인지 확인
        public Hamster hamster;
        public GameObject deathPlayerPrefab;
        public Text coinText;
        public Image[] Lifes;
        public GameObject UIobjects;//여기에 UI 오브젝트 집어넣고, 게임시작시 한 번에 활성화
        public GameObject[] platforms;//햄스터 발판 
        public GameObject[] backGrounds;//뒷 배경
        //GameSetting
        public static GameManager instance;
        public BackendManager backendManager;
        public backgroundPolling backgroundPolling;
        public BackGroundObjectManager backGroundObjectManager;
        public bool isPlay;
         [Header("#ManagerConnect")]
    public ObjectPooling poolManager;//오브젝트 풀링
    public MapPooling mapPooling;//맵 풀링
    public MapManager mapManager;//맵 관리
    public HamsterManager hamsterManager;//햄스터 데이터 관리
    public Hamster player;
      [Header("#UI Object")]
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
        //햄스터 선택 창
        public GameObject playButton;//게임 시작 버튼
        public GameObject buyButton;//햄스터 구매 버튼

public GameOverUI gameoverUI;//게임 오버 UI 창
public GameObject titleTexts;//타이틀 텍스트 오브젝트들 
public TMP_Text GID_Text;
public Account account_UI;
public Tutorial tutorial_UI;


        void Start()
        {
           // player = GameObject.Find("Player").GetComponent<PlayerController>();
            instance = this;
            Application.targetFrameRate = 90;
            gameShadow.gameObject.SetActive(false);
            hamster.GetComponent<Rigidbody2D>().gravityScale = 0;
        }

    void Awake()
    {
        AudioManager.Instance.PlayBgm(true);    
    }
       private bool isSetting = false; // 코루틴 실행 여부 확인 변수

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
    yield return new WaitForSeconds(1);
    mainCamera.transform.position = new Vector3(0, 0, -10 );

    instance.mapManager.FirstMapSetting();
    instance.mapManager.FirstBackroundSetting();
    AudioManager.Instance.PlayBgm(true); // 배경음

    isPlay = true;
    UIobjects.gameObject.SetActive(true);
    backGroundAnim.gameObject.SetActive(false);
    startButton.gameObject.SetActive(false);
    player.life = 3;
    player.LifeCheak();
    isPaused = false;
    characterSelectUI.gameObject.SetActive(false);
    title.gameObject.SetActive(false);
    backGroundObjectManager.CreateCloud(); // 구름 오브젝트 생성
    

    // 초기 데이터 세팅
    instance.hamster.HamsterFirstSetting();
    pauseButtons.gameObject.SetActive(false);
    backGround.gameObject.SetActive(false); // 어두운 배경 해제
    instance.hamster.jump.moveSpeed = 10; // 오리지널 스피드
    instance.hamster.life = 3;
    instance.hamster.LifeCheak();
    seedCounter = 0;
    hamster.transform.position = new Vector3(-6.5f, 4, 0); // 햄스터 위치 조정
    hamster.GetComponent<Rigidbody2D>().gravityScale = 5;
 if(backendManager.s_bestScore == 0){
        //최고 기록이 0이라면 튜토리얼 실행
        tutorial_UI.gameObject.SetActive(true);
        tutorial_UI.Init();
        }
    isSetting = false; // 코루틴이 종료되었으므로 다시 실행 가능

   
}


        public void ShowCharacterSeletedUI(){
             AudioManager.Instance.PlaySfx(AudioManager.Sfx.button);//버튼클릭
           StartCoroutine(ShowCharacterSeletedUI_Corutine());
        }
        IEnumerator ShowCharacterSeletedUI_Corutine(){
             //타이틀 화면에서 게임시작 누르면 캐릭터 선택창으로 넘어가는 함수
              ChangeSceneEffect.gameObject.SetActive(true);
              yield return new WaitForSeconds(1);//1초 뒤 활성화

             instance.hamsterManager.GetHamsterList();//보유 햄스터에 따른 프레임 초기화
             
             // logo.gameObject.SetActive(false);//로고 비활성화
            backGroundAnim.gameObject.SetActive(true);
            characterSelectUI.gameObject.SetActive(true);
            characterSelectUI_BackGround.gameObject.SetActive(true);
           
        }
        public void RetrunMainScene(){
            AudioManager.Instance.PlaySfx(AudioManager.Sfx.button);//버튼클릭
          StartCoroutine(RetrunMainScene_Corutine());


        }
        IEnumerator RetrunMainScene_Corutine(){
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

        public void ReStart(){
            SceneManager.LoadScene(0);
            Time.timeScale = 1;
            //logo.gameObject.SetActive(true);//로고 활성화
            restartButton.gameObject.SetActive(false);
        }

        public void GameOver(){
    backGroundObjectManager.StopCloudCreation();//구름 오브젝트 생성 중지
    AudioManager.Instance.PlaySfx(AudioManager.Sfx.gameOver);
    //restartButton.gameObject.SetActive(true);
    Time.timeScale = 0; // 게임 시간 정지
    gameoverUI.gameObject.SetActive(true);
    //backGround.gameObject.SetActive(true);
    isPaused = true;
    isPlay = false;
    float distance = GameManager.instance.hamster.distance;
    
    // 점수 UI 표시
    gameoverUI.ShowFinalScore(seedCounter, hamster.totalComboCount, hamster.maxComboCount, hamster.distance);
    
    // 주석 처리된 최고 기록 확인 코드
    //GameManager.instance.dataManager.CheakBestScore(distance);//Data메니져에서 최고기록 계산
}

        public void ShowCharacterInfo(){
            characterInfoUI.gameObject.SetActive(true);
            AudioManager.Instance.PlaySfx(AudioManager.Sfx.button);

        }

        public void HideCharacterInfo(){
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

    public void ReturnTitle(){
        StartCoroutine(CorutineReturnTitle());
    }
    IEnumerator CorutineReturnTitle(){
         backGroundObjectManager.StopCloudCreation();//구름 오브젝트 생성
         
        AudioManager.Instance.PlaySfx(AudioManager.Sfx.button);
       // ChangeSceneEffect.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(0); 
         //ReStart(); 2025 05 08 테스트
         RetrunMainScene();
    }

    public void RetrySetting(){
         AudioManager.Instance.PlaySfx(AudioManager.Sfx.button);
      //  StartCoroutine(CorutineRetrySetting());
    }
    IEnumerator CorutineRetrySetting(){
        ChangeSceneEffect.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(1f); 
          AudioManager.Instance.PlayBgm(true);//배경음
           backGroundObjectManager.CreateCloud();//구름 오브젝트 생성
         
         //초기 데이터 세팅
        pauseButtons.gameObject.SetActive(false);
        backGround.gameObject.SetActive(false);//어두운 배경 해제
        instance.hamster.jump.moveSpeed = 10;//오리진 스피드
        instance.hamster.life = 3;
        instance.hamster.LifeCheak();
        seedCounter = 0;


        //플랫폼 초기 세팅
        for(int i = 0; i <platforms.Length; i++){
            platforms[i].GetComponent<Repostiton>().enabled = false;//세팅중 비활성화
            backGrounds[i].GetComponent<Repostiton>().enabled = false;//세팅중 비활성화
        }

        for(int i = 0; i <platforms.Length; i++){
            platforms[i].transform.position = new Vector3(i * 35, 0, 0);//플랫폼 초기값 세팅
             backGrounds[i].transform.position = new Vector3(i * 125, 0, 0);//플랫폼 초기값 세팅
        }
         instance.hamster.transform.position = new Vector3(-6.5f,0,0);
         Time.timeScale = 1; //
         isPaused = false;//일시정지 해제
          yield return new WaitForSecondsRealtime(1f); 
          for(int i = 0; i <platforms.Length; i++){
            platforms[i].GetComponent<Repostiton>().enabled = true;//세팅후 활성화
            backGrounds[i].GetComponent<Repostiton>().enabled = true;//세팅후 활성화
        }
    } 

    public void Show_Account_UI()
    {
        account_UI.gameObject.SetActive(true);
        account_UI.Init();
    }
    public void Hide_Account_UI(){
        Time.timeScale = 1;//애니메이션 재생
        account_UI.gameObject.SetActive(false);
    }
}



