using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BackGroundObjectManager : MonoBehaviour
{
    private Coroutine cloudCoroutine;
    private bool isRunning = false;
    public Sprite[] clouds;

    public void CreateCloud()
    {
        if (cloudCoroutine == null) // 이미 실행 중이면 중복 실행 방지
        {
            isRunning = true;
            cloudCoroutine = StartCoroutine(CorutineCreateCloud());
        }
    }

    IEnumerator CorutineCreateCloud()
    {
        while (isRunning)
        {
            int randomOffset_Time = Random.Range(10, 20); // 2초~ 19사이에서 구름 랜덤 생성
            int randomOffset_Y = Random.Range(-200, 200); 
            int cloudPoolNumber = 0;

            GameObject cloudParent = GameManager.instance.backgroundPolling.Get(cloudPoolNumber); // 생성

            if (cloudParent != null)
            {
                // 구름 이미지 랜덤 세팅
                Image cloud = cloudParent.GetComponentInChildren<Image>();
                int randomImage = Random.Range(0, clouds.Length); // clouds.Length를 사용하여 유효한 범위 보장
                cloud.sprite = clouds[randomImage];

               // 구름 속도 세팅
                float randomSpeed = Random.Range(0.5f, 1f);

                Animator cloudAnimator = cloud.GetComponent<Animator>();
                if (cloudAnimator != null)
                {
                    cloudAnimator.speed = randomSpeed;
                    Debug.Log(randomSpeed);
                }else{
                    Debug.Log("애니메이터가 존재하지 않습니다.");
                }
                // 위치 설정
                RectTransform rectTransform = cloudParent.GetComponent<RectTransform>();
                rectTransform.anchoredPosition = new Vector2(1500, randomOffset_Y); // y축 랜덤 설정

                cloudParent.SetActive(true);
            }
            yield return new WaitForSeconds(randomOffset_Time); // 다음 생성까지의 대기 시
        }

        cloudCoroutine = null; // 코루틴 종료 후 변수 초기화
    }

    public void StopCloudCreation()
    {
        isRunning = false;
        if (cloudCoroutine != null)
        {
            StopCoroutine(cloudCoroutine); // 기존 코루틴 강제 종료
            cloudCoroutine = null;
        }
    }
}
