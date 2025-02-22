using System.Collections;
using Platformer;
using TMPro;
using UnityEngine;
using UnityEngine.Android;

public class Hamster : MonoBehaviour
{

    private Rigidbody2D rb; // Rigidbody2D 컴포넌트
    Animator anim;
    public Transform coinPoint;
    SpriteRenderer spr;
    public JumpScript jump;
    private bool nowHit;//true일때 무적
    //Info

    public int life;
  

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spr = GetComponent<SpriteRenderer>();
        jump = GetComponent<JumpScript>();

    }

    void Update()
    {
    

    }

    private void OnTriggerEnter2D(Collider2D other) {
    
        if(other.gameObject.tag == "Coin"){
            GameManager.instance.coinsCounter++;
            other.gameObject.SetActive(false);
        }

        if(other.gameObject.tag == "Enemy"){
            if(nowHit == true)
                return;

            if(life <= 1){
                anim.SetBool("Death", true);//사망 모션 연출
                //GameManager.instance.GameOver(); 해당 코드는 애니메이션 이벤트 트리거
            }
            else{
                StartCoroutine(Hit());
            }

          
        }
    }
    public void CallDeathEvent(){
            GameManager.instance.GameOver();
    }

    

    IEnumerator Hit(){

        //피격 상태ON
        nowHit = true;

        //속도 일시적 하락
        float originspeed = jump.moveSpeed;
        jump.moveSpeed = 4;

        //life스프라이트 설정
        life += -1;
        LifeCheak();
        StartCoroutine(LifeAnimation_Hit());
        
        // 핸드폰 진동 (모바일 환경에서만 작동)
        if (SystemInfo.supportsVibration)
        {
            Handheld.Vibrate();
        }

         // 투명도 변경
        Color originalColor = spr.color;
        spr.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.5f);
        yield return new WaitForSeconds(2f);

        jump.moveSpeed = originspeed;
        spr.color = originalColor;
        nowHit = false;
    }
    IEnumerator LifeAnimation_Hit(){
        //라이프 깜빡임 연출
        GameManager.instance.Lifes[life].gameObject.SetActive(true);
        yield return new WaitForSeconds(0.2f);
         GameManager.instance.Lifes[life].gameObject.SetActive(false);
        yield return new WaitForSeconds(0.2f);
         GameManager.instance.Lifes[life].gameObject.SetActive(true);
        yield return new WaitForSeconds(0.2f);
         GameManager.instance.Lifes[life].gameObject.SetActive(false);
          yield return new WaitForSeconds(0.2f);
         GameManager.instance.Lifes[life].gameObject.SetActive(true);
        yield return new WaitForSeconds(0.2f);
         GameManager.instance.Lifes[life].gameObject.SetActive(false);
    }
    public void LifeCheak(){
        //현재 라이프를 확인하여 화면에 표시
        int maxLife = 10;
        int spriteLife = life;
        for(int i =0; i < maxLife; i++){
            //초기화
            GameManager.instance.Lifes[i].gameObject.SetActive(false);
        }
        for(int i =0; i < spriteLife; i++){
            //현재 라이프만큼 활성화
            GameManager.instance.Lifes[i].gameObject.SetActive(true);
        }


    }
}


    

