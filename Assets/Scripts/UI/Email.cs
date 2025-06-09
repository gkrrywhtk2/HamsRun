using UnityEngine;
using UnityEngine.Networking; // 추가

public class Email : MonoBehaviour
{
    public void OnClickEvent()
    {
        string mailto = "maindistudio@gmail.com";
        string subject = EscapeURL("버그 리포트 / 기타 문의사항");
        string body = EscapeURL
        (
            "이 곳에 내용을 작성해주세요. \n\n\n\n" +
            "________" +
            "Device Model : " + SystemInfo.deviceModel + "\n\n" +
            "Device OS : " + SystemInfo.operatingSystem + "\n\n" +
            "________"
        );

        Application.OpenURL("mailto:" + mailto + "?subject=" + subject + "&body=" + body);
        Debug.Log("email");
    }

    private string EscapeURL(string url)
    {
        return UnityWebRequest.EscapeURL(url).Replace("+", "%20");
    }
}