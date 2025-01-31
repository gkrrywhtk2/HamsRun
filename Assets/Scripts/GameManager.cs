using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


    public class GameManager : MonoBehaviour
    {
        public int coinsCounter = 0;

        public GameObject playerGameObject;
        public GameObject restartButton;
        public GameObject backGround;//일시정지 시 배경 어둡게;
        private bool isPaused = false; // 게임이 일시정지 상태인지 확인
        public Hamster hamster;
        public GameObject deathPlayerPrefab;
        public Text coinText;
        public Image[] Lifes;
        //GameSetting
        public static GameManager instance;
    
       

        public bool isPlay;
         [Header("#ManagerConnect")]
    public ObjectPooling poolManager;//오브젝트 풀링
    public Hamster player;

        void Start()
        {
           // player = GameObject.Find("Player").GetComponent<PlayerController>();
            instance = this;
            Application.targetFrameRate = 90;
            StartSetting();
        }

        public void StartSetting(){
            player.life = 3;
            player.LifeCheak();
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
    }

    public void ResumeGame()
    {
        Time.timeScale = 1; // 게임 시간 재개
          backGround.gameObject.SetActive(false);
        isPaused = false;
    }


    
}



