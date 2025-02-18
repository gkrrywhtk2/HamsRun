using UnityEngine;
using BackEnd;
using TMPro;

public class BackendManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TMP_Text debugLog;
    void Start()
    {
        var bro = Backend.Initialize();

        if (bro.IsSuccess())
        {
            debugLog.text = "succees" + bro;
            Debug.Log("�鿣�� �ʱ�ȭ ���� : " + bro);
        }
        else
        {
            debugLog.text = "fail" + bro;
            Debug.Log("�鿣�� �ʱ�ȭ ���� : " + bro);
        }
    }

    
}
