using BackEnd;
using UnityEngine;

public class BackendLogin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartGuestLogin()
    {
        BackendReturnObject bro = Backend.BMember.GuestLogin("�Խ�Ʈ �α���");
        if (bro.IsSuccess())
        {
            GameManager.instance.backendManager.debugLog.text = "Suceess" + bro;
            Debug.Log("�Խ�Ʈ �α��� ����");
        }
        else
        {
             GameManager.instance.backendManager.debugLog.text = "Suceess" + bro;
            Debug.Log("�Խ�Ʈ �α��� ����");
        }
    }
}
