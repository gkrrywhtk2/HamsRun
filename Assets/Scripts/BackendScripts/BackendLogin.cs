using BackEnd;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BackendLogin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartGuestLogin()
    {
        BackendReturnObject bro = Backend.BMember.GuestLogin("게스트 로그인");
        if (bro.IsSuccess())
        {
            Debug.Log("게스트 로그인 성공");
        }
        else
        {
            Debug.Log("게스트 로그인 실패");
        }
    }
}
