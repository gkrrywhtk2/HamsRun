using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class Tutorial : MonoBehaviour
{
    [Header("UI요소")]
    public Image mainImage;//메인 이미지
    public Sprite[] imageSprite;//메인 이미지 대치용 스프라이트
    public GameObject leftArrow;//왼쪽 화살표
    public GameObject rightArrow;//오른쪽 화살표
    public GameObject gameStart;//게임 시작
    public TMP_Text desc_Text;//설명 텍스트
    private int page;//페이지에 따른 연출


    public void Init()
    {
        //초기화
        gameObject.SetActive(true);
        Time.timeScale = 0; // 게임 시간 정지
        page = 0;
        PageSetting(page);
    }
    public void PageSetting(int page)
    {
        //페이지에 따른 분기
        switch(page){
            case 0 :
            leftArrow.SetActive(false);//최초 페이지임으로 왼쪽 이동 버튼 비활성화
            rightArrow.SetActive(true);//오른쪽 페이지 이동 버튼 활성화
            gameStart.SetActive(false);//게임 시작 버튼 비활성화
            mainImage.sprite = imageSprite[0];//0번 스프라이트로 세팅
            desc_Text.text = "장애물을 피해 최대한 먼 거리를 달려보세요!";
            break;

            case 1 :
            leftArrow.SetActive(true);//화살표 버튼 활성화
            rightArrow.SetActive(true);//오른쪽 페이지 이동 버튼 활성화
            gameStart.SetActive(false);//게임 시작 버튼 비활성화
            mainImage.sprite = imageSprite[1];//1번 스프라이트로 세팅
            desc_Text.text = "점프 게이지를 모으면 더 높이 점프할 수 있어요";
            break;

            case 2 :
            leftArrow.SetActive(true);//화살표 버튼 활성화
            rightArrow.SetActive(true);//오른쪽 페이지 이동 버튼 활성화
            gameStart.SetActive(false);//게임 시작 버튼 비활성화
            mainImage.sprite = imageSprite[2];//1번 스프라이트로 세팅
            desc_Text.text = "공중에서 꾹 누르면 더 멀리가요";
            break;

            case 3 :
            leftArrow.SetActive(true);//화살표 버튼 활성화
            rightArrow.SetActive(true);//오른쪽 페이지 이동 버튼 활성화
            gameStart.SetActive(false);//게임 시작 버튼 비활성화
            mainImage.sprite = imageSprite[3];//1번 스프라이트로 세팅
            desc_Text.text = "콤보 아이템을 연속으로 먹으면 점수를 더 받아요";
            break;


            case 4 :
            leftArrow.SetActive(true);//활성화
            rightArrow.SetActive(false);//비활성화
            gameStart.SetActive(true);//게임 시작 버튼 비활성화
            mainImage.sprite = imageSprite[4];//1번 스프라이트로 세팅
            desc_Text.text = "해씨를 모으면 새로운 햄스터를 뽑을 수 있어요";
            break;

            default :
            break;
        }
    }
    public void Button_Left()
    {
        //이전 페이지 이동 매서드
        if(page <= 0)
            return;

        page--;
        PageSetting(page);
    }
    public void Button_Right()
    {
        //이전 페이지 이동 매서드
        if(page >= 4)
            return;
            
        page++;
        PageSetting(page);
    }
    public void Button_Start()
    {
        if(GameManager.instance.isPlay == true)
            Time.timeScale = 1; // 게임 시간 재생

        this.gameObject.SetActive(false);//이 게임오브젝트를 비활성화
    }
}
