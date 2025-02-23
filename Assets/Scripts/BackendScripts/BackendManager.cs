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
    public TMP_Text moblieLog;


    public TextMeshProUGUI coinText;
    void Start()
    {
        var bro = Backend.Initialize();

        if (bro.IsSuccess())
        {
            Debug.Log("백엔드 초기화 성공 : " + bro);
            moblieLog.text = "백엔드 초기화 성공 : " + bro;
            
            AutoLogin();
        }
        else
        {
            Debug.Log("백엔드 초기화 실패 : " + bro);
            moblieLog.text = "백엔드 초기화 실패 : " + bro;
        }
    }

    private void AutoLogin()
    {
        BackendReturnObject bro = Backend.BMember.LoginWithTheBackendToken();
        if (bro.IsSuccess())
        {
            Debug.Log("자동 로그인 성공"); //statusCode : 201
             moblieLog.text = "자동 로그인 성공 : ";
        }
        else
        {
            Debug.Log("자동 로그인 실패");
             moblieLog.text = "자동 로그인 실패 : ";
        }
    }

    public void StartGuestLogin()
    {
        BackendReturnObject bro = Backend.BMember.GuestLogin("게스트 로그인");
        if (bro.IsSuccess())
        {
            Debug.Log("게스트 로그인 성공 : " + bro);
              moblieLog.text = "게스트 로그인 성공 : " + bro;
            InitUserData();
        }
        else
        {
             moblieLog.text = "게스트 로그인 실패 : " + bro;
            Debug.Log("게스트 로그인 실패 : " + bro);
        }
    }

    public void StartLogout()
    {
        // 서버에 유저 등록은 되어있음

        Backend.BMember.DeleteGuestInfo(); //기기 로컬 데이터 삭제

        BackendReturnObject bro = Backend.BMember.Logout(); //Delete AccessToken, RefreshToken
        if (bro.IsSuccess())
        {
            Debug.Log("로그아웃 성공 : " + bro); //statusCode : 204
        }
        else
        {
            Debug.Log("로그아웃 실패 : " + bro);
        }
    }

    public void StartSignOut()
    {
        // 유저 삭제
        Where where = new Where();

        BackendReturnObject bro = Backend.GameData.Delete("USER_DATA", where);
        if (bro.IsSuccess())
        {
            Debug.Log("유저 게임 정보 삭제 완료");
             moblieLog.text = "유저 게임 정보 삭제 완료";
        }
        else
        {
            Debug.Log("유저 게임 정보 삭제 실패");
             moblieLog.text = "유저 게임 정보 삭제 실패";
        }

        Backend.BMember.DeleteGuestInfo(); //기기 로컬 데이터 삭제
        Backend.BMember.WithdrawAccount(0); //즉시 회원 탈퇴
        Debug.Log("회원 탈퇴 완료");
    }

    public void InitUserData()
    {
        Debug.Log("초기 데이터 삽입 시작");

        BackendReturnObject bro = Backend.BMember.GetUserInfo();

        userData.gamerId = bro.GetReturnValuetoJSON()["row"]["gamerId"].ToString();
        userData.coin = 0;

        Param param = new Param();
        param.Add("gamerId", userData.gamerId);
        param.Add("coin", userData.coin);

        var bro2 = Backend.GameData.Insert("USER_DATA", param);
        if (bro2.IsSuccess())
        {
            Debug.Log("초기 데이터 삽입 성공");
        }
    }
    public void GetUserData()
    {
        Debug.Log("유저 데이터 조회 시작");

        var bro = Backend.GameData.GetMyData("USER_DATA", new Where());
        if (bro.IsSuccess())
        {
            Debug.Log("유저 데이터 조회 성공 : " + bro);
            LitJson.JsonData gameDataJson = bro.FlattenRows(); //Json으로 리턴된 데이터를 받아옴

            //받아온 데이터 개수가 0이면 데이터 존재 x
            if (gameDataJson.Count <= 0)
            {
                Debug.LogWarning("데이터가 존재하지 않음");
            }
            else
            {
                Debug.Log(
                    $"유저 데이터 출력\n" +
                    $"gamerId : {gameDataJson[0]["gamerId"].ToString()}\n" +
                    $"coin : {gameDataJson[0]["coin"].ToString()}"
                    );

            }
        }
        else
        {
            Debug.Log("유저 데이터 조회 실패" + bro);
        }
    }

    public void UpdateUserData()
    {
        Debug.Log("유저 데이터 수정 시작");

        var bro = Backend.GameData.GetMyData("USER_DATA", new Where());
        if (bro.IsSuccess())
        {
            Debug.Log("유저 데이터 수정 중...");

            userData.coin = int.Parse(coinText.text);

            Param param = new Param();

            param.AddCalculation("coin", GameInfoOperator.addition, userData.coin);

            var bro2 = Backend.GameData.UpdateWithCalculation("USER_DATA", new Where(), param);
            userData.coin = 0;
            Debug.Log("유저 데이터 수정 성공");
        }
        else
        {
            Debug.Log("유저 데이터 수정 실패" + bro);
        }

    }

}
