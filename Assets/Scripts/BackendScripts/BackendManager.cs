using UnityEngine;
using UnityEngine.UI;
using BackEnd;
using TMPro;
using JetBrains.Annotations;
using UnityEngine.Video;
using NUnit.Framework;

public class BackendManager : MonoBehaviour
{
    BackendUserData userData = new BackendUserData();


    public TextMeshProUGUI coinText;
    void Start()
    {
        var bro = Backend.Initialize();

        if (bro.IsSuccess())
        {
            Debug.Log("�鿣�� �ʱ�ȭ ���� : " + bro);
            Debug.Log("자동 로그인 성공 : " + bro);
            AutoLogin();
        }
        else
        {
            Debug.Log("�鿣�� �ʱ�ȭ ���� : " + bro);
             Debug.Log("자동 로그인 실패 : " + bro);
        }
    }

    private void AutoLogin()
    {
        BackendReturnObject bro = Backend.BMember.LoginWithTheBackendToken();
        if (bro.IsSuccess())
        {
            Debug.Log("�ڵ� �α��� ����"); //statusCode : 201
        }
        else
        {
            Debug.Log("�ڵ� �α��� ����");
        }
    }

    public void StartGuestLogin()
    {
        BackendReturnObject bro = Backend.BMember.GuestLogin("�Խ�Ʈ �α���");
        if (bro.IsSuccess())
        {
            Debug.Log("�Խ�Ʈ �α��� ���� : "+bro);
            InitUserData();
        }
        else
        {
            Debug.Log("�Խ�Ʈ �α��� ���� : "+bro);
        }
    }

    public void StartLogout()
    {
        // ������ ���� ����� �Ǿ�����

        Backend.BMember.DeleteGuestInfo(); //��� ���� ������ ����
        
        BackendReturnObject bro = Backend.BMember.Logout(); //Delete AccessToken, RefreshToken
        if (bro.IsSuccess())
        {
            Debug.Log("�α׾ƿ� ���� : " + bro); //statusCode : 204
        }
        else
        {
            Debug.Log("�α׾ƿ� ���� : " + bro);
        }
    }

    public void StartSignOut()
    {
        // ���� ����

        Backend.BMember.WithdrawAccount(); //��� ȸ�� Ż��
        Debug.Log("ȸ�� Ż�� �Ϸ�");
    }

    public void InitUserData()
    {
        Debug.Log("�ʱ� ������ ���� ����");

        BackendReturnObject bro = Backend.BMember.GetUserInfo();

        userData.gamerId = bro.GetReturnValuetoJSON()["row"]["gamerId"].ToString();
        userData.coin = 0;

        Param param = new Param();
        param.Add("gamerId", userData.gamerId);
        param.Add("coin", userData.coin);

        var bro2 = Backend.GameData.Insert("USER_DATA", param);
        if (bro2.IsSuccess())
        {
            Debug.Log("�ʱ� ������ ���� ����");
        }
    }
    public void GetUserData()
    {
        Debug.Log("���� ������ ��ȸ ����");

        var bro = Backend.GameData.GetMyData("USER_DATA", new Where());
        if (bro.IsSuccess())
        {
            Debug.Log("���� ������ ��ȸ ���� : "+bro);
            LitJson.JsonData gameDataJson = bro.FlattenRows(); //Json���� ���ϵ� �����͸� �޾ƿ�
            Debug.Log("JSON : "+ gameDataJson.ToJson());

            //�޾ƿ� ������ ������ 0�̸� ������ ���� x
            if (gameDataJson.Count <= 0)
            {
                Debug.LogWarning("�����Ͱ� �������� ����");
            }
            else
            {
                Debug.Log(
                    $"���� ������ ���\n"+
                    $"gamerId : {gameDataJson[0]["gamerId"].ToString()}\n" +
                    $"coin : {gameDataJson[0]["coin"].ToString()}"
                    );
                    
            }
        }
        else
        {
            Debug.Log("���� ������ ��ȸ ����" + bro);
        }
    }

    public void UpdateUserData()
    {
        Debug.Log("���� ������ ���� ����");

        var bro = Backend.GameData.GetMyData("USER_DATA", new Where());
        if (bro.IsSuccess())
        {
            Debug.Log("���� ������ ���� ��...");

            userData.coin = int.Parse(coinText.text);

            Param param = new Param();

            param.AddCalculation("coin", GameInfoOperator.addition, userData.coin);

            var bro2 = Backend.GameData.UpdateWithCalculation("USER_DATA",new Where(), param);
            userData.coin = 0;
            Debug.Log("���� ������ ���� ����");
        }
        else
        {
            Debug.Log("���� ������ ���� ����" + bro);
        }

    }

}
