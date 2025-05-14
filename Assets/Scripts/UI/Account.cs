using TMPro;
using UnityEngine;

public class Account : MonoBehaviour
{
    [Header("UI요소")]
    public TMP_Text gamerID_Text;
    public TMP_Text earnedSeed_Text;
    public TMP_Text bestScore_Text;
    BackendManager backend;
    public GameObject developer_UI;//개발자 크레딧 UI


    private void Awake()
    {
        backend = GameManager.instance.backendManager;
    }
    public void Init()
    {
        Time.timeScale = 0;//애니메이션 종료
        gamerID_Text.text = backend.s_gamerID;
        earnedSeed_Text.text = backend.s_coin.ToString();
        bestScore_Text.text = backend.s_bestScore.ToString();
    }

    public void Show_Tutorial()
    {
        //튜토리얼 보여주는 함수
        GameManager.instance.tutorial_UI.gameObject.SetActive(true);
        GameManager.instance.tutorial_UI.Init();
    }
    public void Show_Developer()
    {
        developer_UI.SetActive(true);
    }
    public void Hide_Developer()
    {
        developer_UI.SetActive(false);
    }
}
