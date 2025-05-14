using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameOverUI : MonoBehaviour
{
    [Header("UI 요소")]
    public TMP_Text scoreText;//최종점수 Text
    public TMP_Text seedScoreText;//획득한 해씨 Text
    public TMP_Text comboScoreText;//콤보 Text;
    public TMP_Text beforeBestScoreText;//이전 최고기록 Text  
    private int displayedScore = 0; // 현재 표시 중인 점수
    public Animator bestScoreAnim;
    private bool buttonLock;//점수 연출 끝난 이후에 버튼 작동 가능하도록

    public void ShowFinalScore(int seedScore, int totalcomboScore, int maxComboScore, float distance )
    {
        Init();
        int finalScore = (int)(distance * 10) + (totalcomboScore * 50) + (maxComboScore * 150);
        StopAllCoroutines(); // 기존 코루틴이 있다면 중지
        StartCoroutine(AnimateScore(displayedScore, finalScore, 1.5f, seedScore,totalcomboScore )); // 1.5초 동안 증가
        GameManager.instance.backendManager.update_AllData(seedScore,finalScore);//서버로 데이터 저장
    }

    IEnumerator AnimateScore(int startScore, int targetScore, float duration, int seedScore, int totalcomboScore)
    {
        
        float time = 0;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime; // ✅ Time.unscaledDeltaTime 사용
            displayedScore = (int)Mathf.Lerp(startScore, targetScore, time / duration);
            scoreText.text = displayedScore.ToString("N0") + "점"; // 100,000 형식으로 표시
            yield return null;
        }
        // 최종 점수 보정
        displayedScore = targetScore;
        scoreText.text = displayedScore.ToString("N0") + "점";
        seedScoreText.gameObject.SetActive(true);
        seedScoreText.text = seedScore.ToString() + "개";

        yield return new WaitForSecondsRealtime(0.5f); // ✅ TimeScale에 영향받지 않음

        comboScoreText.gameObject.SetActive(true);
        comboScoreText.text = totalcomboScore.ToString() + "개";

        yield return new WaitForSecondsRealtime(0.5f); // ✅ TimeScale에 영향받지 않음

        if(targetScore == GameManager.instance.backendManager.s_bestScore)
        {
            bestScoreAnim.SetTrigger("Play");//최고 점수라면 최고 점수 이펙트
            beforeBestScoreText.text = "최고 기록 갱신! : " + targetScore + " 점";
        }

        //연출 종료 버튼락 해제
        buttonLock = false;   
    }

    public void Init()
    {
        seedScoreText.gameObject.SetActive(false);
        comboScoreText.gameObject.SetActive(false);
        scoreText.text = "";
        displayedScore = 0;
        beforeBestScoreText.text = "이전 최고 기록 : " + GameManager.instance.backendManager.s_bestScore.ToString() + " 점";
        buttonLock = true;
    }
    public void ReStart()
    {
        if(buttonLock == true)
            return;
        
        GameManager.instance.StartButton();
    }
    public void ReturnTitle()
    {
        if(buttonLock == true)
            return;
        
        GameManager.instance.RetrunMainScene();
    }
    
}
