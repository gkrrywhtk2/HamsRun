using UnityEngine;
using BackEnd;
using TMPro;
using System.Collections.Generic;
using LitJson;

public class BackendManager : MonoBehaviour
{

    public string s_gamerID; //게이머ID
    public float s_bestScore;//유저의 최고 점수 저장
    public int s_coin;//현재 재화 보유량
    public List<bool> s_ownedHamsterList = new List<bool>();//보유한 햄스터 리스트


    //서버 연동 및 초기 설정 
    void Start()
    {
        var bro = Backend.Initialize();

        if (bro.IsSuccess())
        {
            //Debug.Log("✅ 뒤끝 초기화 성공");
            GuestLogin();
        }
        else
        {
            //Debug.LogError($"❌ 뒤끝 초기화 실패: {bro.GetMessage()}");
            if (bro.StatusCode == 0 || bro.GetMessage().Contains("HttpRequestException"))
            {
                //moblieLog.text = "인터넷 연결을 확인해주세요.";
                GameManager.instance.uiManager.PopUp_Warning.SetActive(true);
            }
            else
            {
                //moblieLog.text = "서버 초기화 실패. 잠시 후 다시 시도해주세요.";
            }
        }
    }

        private void GuestLogin()
    {
        BackendReturnObject guest = Backend.BMember.GuestLogin("게스트 로그인으로 로그인함");

        if (guest.IsSuccess())
        {
            Debug.Log("✅ 게스트 로그인 성공");
            init_DataSetup();
            return;
        }

        Debug.LogWarning($"⚠️ 첫 번째 게스트 로그인 실패: {guest.GetMessage()}");
        // 1회 재시도
        BackendReturnObject retryGuest = Backend.BMember.GuestLogin("게스트 로그인 재시도");
        if (retryGuest.IsSuccess())
        {
            Debug.Log("✅ 재시도 후 게스트 로그인 성공");
            init_DataSetup();
            return;
        }

        // 서버 점검 확인 먼저 하고, 이후 흐름은 그 안에서 제어
        Backend.Utils.GetServerStatus(callback =>
        {
            if (callback.IsSuccess())
            {
                int serverStatus = int.Parse(callback.GetReturnValuetoJSON()["serverStatus"].ToString());

                if (serverStatus == 2)
                {
                    Debug.LogWarning("🔧 현재 서버 점검 중입니다.");
                    //moblieLog.text = "현재 서버 점검 중입니다.";
                    GameManager.instance.uiManager.PopUp_Server.SetActive(true);
                    return;
                }
            }

            if(retryGuest.GetMessage() == "bad customId, 잘못된 customId 입니다"){
                Debug.LogWarning("❌ 세션 만료 or 서버 유저 정보 없음 ➡️ 로컬 토큰 삭제");
                ClearLocalToken();
                return;
            }

            // 서버 점검 아니면 여기서 나머지 에러 처리
            if (retryGuest.IsTooManyRequestError())
            {
                Debug.LogWarning("🚫 단기간에 너무 많은 요청을 보냄 (rate limit)");
                //moblieLog.text = "요청이 너무 많습니다. 잠시 후 다시 시도해주세요.";
                return;
            }

            string status_S = retryGuest.GetStatusCode();
            int status = int.Parse(status_S);
            string errorCode = retryGuest.GetErrorCode();
            string errorMessage = retryGuest.GetErrorMessage();
            string fullMsg = retryGuest.GetMessage();

            Debug.LogError($"❌ 재시도 실패 ➔ 상태 코드: {status}, 오류 코드: {errorCode}, 메시지: {fullMsg}");

            if (status >= 500)
            {
                Debug.LogWarning("🛠 서버 오류 (5xx) ➡️ 재시도 유도");
                //moblieLog.text = "서버 오류입니다. 잠시 후 다시 시도해주세요.";
                return;
            }

            // 기타 오류 처리 가능
        });
    }


    private void ClearLocalToken()
    {
        Backend.BMember.DeleteGuestInfo(); // 기기 로컬 토큰 삭제
        Debug.Log("✅ 로컬 토큰 삭제 완료. 앱을 재시작합니다.");
        QuitGame();
    }


        // 서버에 저장된 데이터를 불러옴
    public void init_DataSetup()
    {
        Debug.Log("🔹 초기 데이터 셋업 시작");

        var bro = Backend.GameData.GetMyData("USER_DATA", new Where());
        Debug.Log($"📄 데이터 조회 결과: StatusCode={bro.StatusCode}, Message={bro.GetMessage()}");

        if (!bro.IsSuccess())
        {
            Debug.LogError("❌ 데이터 셋업 실패: " + bro.GetMessage());
            return;
        }

        LitJson.JsonData gameDataJson = bro.FlattenRows();

        // ✅ 데이터가 없으면 초기화
        if (gameDataJson.Count <= 0)
        {
            Debug.LogWarning("⚠️ 데이터 없음 ➔ 초기 데이터 삽입 시도");

            if (Init_UserData())
            {
                Debug.Log("✅ 초기 데이터 삽입 성공");
                //ProceedToNextStep();   // 삽입 후 바로 다음 단계
            }
            else
            {
                Debug.LogError("❌ 초기 데이터 삽입 실패 ➔ 셋업 중단");
            }
            return;
        }

        // ⭐ 기존 데이터 파싱
        Debug.Log("🔹 기존 데이터 파싱 시작");
        s_gamerID = gameDataJson[0]["s_gamerID"].ToString();
        s_bestScore = float.Parse(gameDataJson[0]["s_bestScore"].ToString());
        s_coin = int.Parse(gameDataJson[0]["s_coin"].ToString());
       // GameManager.instance.account_UI.gamerID_Text.text = s_gamerID;
        

        // 🟢 햄스터 리스트 처리
        if (gameDataJson[0].Keys.Contains("s_ownedHamsterList"))
        {
            LitJson.JsonData jsonDataList = gameDataJson[0]["s_ownedHamsterList"];
            Debug.Log("서버로부터 받은 햄스터 리스트: " + jsonDataList.ToJson());

            s_ownedHamsterList.Clear();
            for (int i = 0; i < jsonDataList.Count; i++)
            {
                s_ownedHamsterList.Add((bool)jsonDataList[i]);
            }
        }
        else
        {
            Debug.LogWarning("⚠️ 햄스터 리스트 없음 ➔ 기본값 설정 및 저장");

            GetOwnedHamsterList();

            Param patchParam = new Param();
            patchParam.Add("s_ownedHamsterList", s_ownedHamsterList);

            var patchBro = Backend.GameData.Update("USER_DATA", new Where(), patchParam);

            if (patchBro.IsSuccess())
            {
                Debug.Log("✅ 햄스터 리스트 필드 추가 성공");
            }
            else
            {
                Debug.LogWarning("❌ 햄스터 리스트 추가 실패: " + patchBro.GetMessage());
            }
        }

        Debug.Log($"✅ 데이터 셋업 완료\nID: {s_gamerID}, Score: {s_bestScore}, Coin: {s_coin}");

        //ProceedToNextStep();   // 기존 유저도 다음 단계로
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
            //moblieLog.text = "유저 게임 정보 삭제 완료";
        }
        else
        {
            Debug.Log("유저 게임 정보 삭제 실패");
            //moblieLog.text = "유저 게임 정보 삭제 실패";
        }

        Backend.BMember.DeleteGuestInfo(); //기기 로컬 데이터 삭제
        Backend.BMember.WithdrawAccount(0); //즉시 회원 탈퇴
        Debug.Log("회원 탈퇴 완료");
    }

    //DB생성을 위한 초기 데이터 삽입
    public bool Init_UserData()
    {
        Param param = new Param();
        Debug.Log("초기 데이터 삽입 시작");

        BackendReturnObject bro = Backend.BMember.GetUserInfo();
        s_gamerID = bro.GetReturnValuetoJSON()["row"]["gamerId"].ToString();
        s_coin = 0;
        s_bestScore = 0;
        GetOwnedHamsterList();  // 기본 햄스터 리스트 세팅

        param.Add("s_gamerID", s_gamerID);
        param.Add("s_coin", s_coin);
        param.Add("s_bestScore", s_bestScore);
        param.Add("s_ownedHamsterList", s_ownedHamsterList);

        var bro2 = Backend.GameData.Insert("USER_DATA", param);

        if (bro2.IsSuccess())
        {
            Debug.Log("초기 데이터 삽입 성공");
            return true;
        }
        else
        {
            Debug.LogError("초기 데이터 삽입 실패: " + bro2.GetMessage());
            return false;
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
        param.Add("s_ownedHamsterList", s_ownedHamsterList);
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
        s_coin += c;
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
        private List<bool> ParseBoolList(string jsonArrayString)
    {
        List<bool> list = new List<bool>();
        JsonData jsonData = JsonMapper.ToObject(jsonArrayString);

        for (int i = 0; i < jsonData.Count; i++)
        {
            list.Add(bool.Parse(jsonData[i].ToString()));
        }

        return list;
    }

    /////
    /// 
     public void GetOwnedHamsterList()
     {
        //서버로부터 보유한 햄스터를 bool 리스트로 받아온다. 햄스터 추가 계획이 없기에 가능한 코드..
        s_ownedHamsterList.Add(true);
        s_ownedHamsterList.Add(false);
        s_ownedHamsterList.Add(false);
        s_ownedHamsterList.Add(false);
        s_ownedHamsterList.Add(false);
        s_ownedHamsterList.Add(false);
        s_ownedHamsterList.Add(false);
        s_ownedHamsterList.Add(false);
        s_ownedHamsterList.Add(false);
        s_ownedHamsterList.Add(false);
        s_ownedHamsterList.Add(false);
    }
    public void WarningOff()
    {
        QuitGame();
    }

    public void QuitGame()
    {
            #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // 유니티 에디터 종료
    #elif UNITY_ANDROID
        AndroidJavaObject activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer")
            .GetStatic<AndroidJavaObject>("currentActivity");
        activity.Call("finish");
        System.Diagnostics.Process.GetCurrentProcess().Kill(); // 강제 종료
    #elif UNITY_IOS
        Application.Quit(); // iOS는 강제종료 제한, 가능하면 사용자에게 안내만
    #else
        Application.Quit(); // 기본 종료
    #endif
    }
}
