using UnityEngine;

public class DataManager : MonoBehaviour
{
    public float bestScore;//유저의 최고 점수 저장
    public float nowScore;//현재 플레이한 판의 점수
    public int playerCoins;//현재 재화 보유량



    public void LoadBestScoreFromServer(float bestScore_Server){
        //서버로부터 서버에 저장된 해당 유저의 최고 점수를 불러와 bestScore에 할당하는 함수
        //어플 실행했을때 바로 호출해야함
        bestScore = bestScore_Server;//이해를 위한 임시 코드
    }

    public void SaveBestScore(){
        //서버에 현재 bestScore를 저장
    
    }
     public void LoadPlayerCoinsFromServer(int Coin_Server){
        //서버로부터 서버에 저장된 해당 유저의 재화보류량을 불러와 playerCoins에 할당하는 함수
        //어플 실행했을때 바로 호출해야함

        playerCoins = Coin_Server;//이해를 위한 임시 코드
    }

     public void SavePlayerCoins(){
        //서버에 현재 playerCoins의 값을 저장
    
    }

    public void CheakBestScore(float score){
        //GameManaer.GameOver()에서 호출, 만약 최고기록이라면 bestScore에 현재 기록 저장
        if(score > bestScore){
            bestScore = score;
        }
    }


}
