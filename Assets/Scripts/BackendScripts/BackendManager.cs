using UnityEngine;
using BackEnd;

public class BackendManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var bro = Backend.Initialize();

        if (bro.IsSuccess())
        {
            Debug.Log("백엔드 초기화 성공 : " + bro);
        }
        else
        {
            Debug.Log("백엔드 초기화 실패 : " + bro);
        }
    }
}
