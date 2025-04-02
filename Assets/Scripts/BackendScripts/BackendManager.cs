using UnityEngine;
using UnityEngine.UI;
using BackEnd;
using TMPro;
using JetBrains.Annotations;
using UnityEngine.Video;
using NUnit.Framework;

public class BackendManager : MonoBehaviour
{

    public string s_gamerID; //게이머ID
    public float s_bestScore;//유저의 최고 점수 저장
    public int s_coin;//현재 재화 보유량

    public TMP_Text moblieLog;


    //서버 연동 및 초기 설정 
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

    //자동 로그인
    private void AutoLogin()
    {
        BackendReturnObject bro = Backend.BMember.LoginWithTheBackendToken();
        if (bro.IsSuccess())
        {
            Debug.Log("자동 로그인 성공"); //statusCode : 201
             moblieLog.text = "자동 로그인 성공 : ";
            init_DataSetup();
        }
        else
        {
            Debug.Log("자동 로그인 실패");
             moblieLog.text = "자동 로그인 실패 : ";
            StartGuestLogin();
        }
    }

    // 서버에 저장된 데이터를 불러옴
    public void init_DataSetup()
    {
        Debug.Log("초기 데이터 셋업 시작");
        var bro = Backend.GameData.GetMyData("USER_DATA", new Where());
        if (bro.IsSuccess())
        {
            Debug.Log("데이터 조회 성공");
            LitJson.JsonData gameDataJson = bro.FlattenRows(); //Json으로 리턴된 데이터를 받아옴

            //받아온 데이터 개수가 0이면 데이터 존재 x
            if (gameDataJson.Count <= 0)
            {
                Debug.LogWarning("데이터가 존재하지 않음");
            }
            else
            {
                s_gamerID = gameDataJson[0]["s_gamerID"].ToString();
                s_bestScore = float.Parse(gameDataJson[0]["s_bestScore"].ToString());
                s_coin = int.Parse(gameDataJson[0]["s_coin"].ToString());
            }
            Debug.Log("초기 데이터 셋업 성공");
            Debug.Log(
                $"gamerID : {s_gamerID}\n"+ 
                $"s_bestScore : {s_bestScore}\n"+
                $"s_coin : {s_coin}\n"
                );
        }
        else
        {
            Debug.Log("초기 데이터 셋업 실패");
        }
        
    }

    //게스트 로그인
    public void StartGuestLogin()
    {
        BackendReturnObject bro = Backend.BMember.GuestLogin("게스트 로그인");
        if (bro.IsSuccess())
        {
            Debug.Log("게스트 로그인 성공 : " + bro);
              moblieLog.text = "게스트 로그인 성공 : " + bro;
            Init_UserData();
        }
        else
        {
             moblieLog.text = "게스트 로그인 실패 : " + bro;
            Debug.Log("게스트 로그인 실패 : " + bro);
        }
    }

    //로그아웃(아직은 안쓰는 코드)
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

    //회원 탈퇴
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

    //DB생성을 위한 초기 데이터 삽입
    public void Init_UserData()
    {
        Param param = new Param();
        Debug.Log("초기 데이터 삽입 시작");

        BackendReturnObject bro = Backend.BMember.GetUserInfo();

        s_gamerID = bro.GetReturnValuetoJSON()["row"]["gamerId"].ToString();
        s_coin = 0;
        s_bestScore = 0;

        param.Add("s_gamerID", s_gamerID);
        param.Add("s_coin", s_coin);
        param.Add("s_bestScore", s_bestScore);

        var bro2 = Backend.GameData.Insert("USER_DATA", param);
        if (bro2.IsSuccess())
        {
            Debug.Log("초기 데이터 삽입 성공");
        }
    }
    
    //DB데이터 조회(현재는 로그만 출력)
    public void get_AllData()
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
                    $"gamerId : {gameDataJson[0]["s_gamerID"].ToString()}\n" +
                    $"coin : {gameDataJson[0]["s_coin"].ToString()}\n"+
                    $"bestScore : {gameDataJson[0]["s_bestScore"].ToString()}"
                    );

            }
        }
        else
        {
            Debug.Log("유저 데이터 조회 실패" + bro);
        }
    }

    public void update_AllData(int seed, float score)
    {
        Param param = new Param();
        Debug.Log("모든 데이터 업데이트 시작");

        set_coin(seed);
        param.Add("s_coin", s_coin);
   

        if (s_bestScore < score)
        {
            set_bestScore(score);
            param.Add("s_bestScore", s_bestScore);

        }

        var bro = Backend.GameData.Update("USER_DATA", new Where(), param);
        
        if (bro.IsSuccess())
        {
            Debug.Log("모든 데이터 업데이트 성공");
        }
        else
        {
            Debug.LogError("모든 데이터 업데이트 실패");
        }


    }

    public string get_gamerID()
    {
        return s_gamerID;
    }
    public void set_gamerID(string ID)
    {
        s_gamerID = ID;
    }
    public void update_gamerID(string ID)
    {
        Param param = new Param();
        s_gamerID = ID;
        param.Add("s_gamerID", s_gamerID);
        var bro = Backend.GameData.Update("USER_DATA", new Where(), param);
        if (bro.IsSuccess())
        {
            Debug.Log("Update GamerID Complete");
        }
        else
        {
            Debug.Log("Update GamerID Failed");
        }
    }
    public int get_coin()
    {
        return s_coin;
    }
    public void set_coin(int c)
    {
        s_coin = c;
    }
    public void update_coin(int coin)
    {
        Param param = new Param();
        s_coin = coin;
        param.Add("s_coin", s_coin);
        var bro = Backend.GameData.Update("USER_DATA", new Where(), param);
        if (bro.IsSuccess())
        {
            Debug.Log("Update GamerID Complete");
        }
        else
        {
            Debug.Log("Update GamerID Failed");
        }
    }
    public float get_bestScore()
    {
        return s_bestScore;
    }
    public void set_bestScore(float s)
    {
        s_bestScore = s;
    }
    public void update_bestScore(float score)
    {
        Param param = new Param();
        s_bestScore = score;
        param.Add("s_bestScore", s_bestScore);
        var bro = Backend.GameData.Update("USER_DATA", new Where(), param);
        if (bro.IsSuccess())
        {
            Debug.Log("Update GamerID Complete");
        }
        else
        {
            Debug.Log("Update GamerID Failed");
        }
    }
}
