using UnityEngine;

public class FlashEvent : MonoBehaviour
{

    public void PlayBGM()
    {
        //메인 브금을 재생하고 스를래쉬 스크린 오브젝트를 비활성화
        AudioManager.Instance.PlayBgm(true);
        transform.parent.gameObject.SetActive(false);
    }
}
