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
    CapsuleCollider2D col;
    public GameObject fallDownStar;//머리위에 별 빙글빙글, 해당 애니메이션 트리거에 gameover 메소드 있음
    public int distance;//이번판 달린거리
    //Info

    public int life;
    public bool nowDead = false;
  

    void Start()
    {
        col = GetComponent<CapsuleCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spr = GetComponent<SpriteRenderer>();
        jump = GetComponent<JumpScript>();

    }

    void Update()
    {
    

    }
    public void LateUpdate()
    {
        if (GameManager.instance.isPlay != true)
            return;
            
         int offset = 7;//보정값 
         distance = Mathf.FloorToInt(transform.position.x)+ offset; // 자연수 변환
    }

    private void OnTriggerEnter2D(Collider2D other) {
    
        if(other.gameObject.tag == "Coin"){
            GameManager.instance.coinsCounter++;
             AudioManager.Instance.PlaySfx(AudioManager.Sfx.getCombo);
            other.gameObject.SetActive(false);
        }
        if(other.gameObject.tag == "Seed"){
           // GameManager.instance.coinsCounter++;
             AudioManager.Instance.PlaySfx(AudioManager.Sfx.getSeed);
            other.gameObject.SetActive(false);
        }

        if(other.gameObject.tag == "Enemy"){
            if(nowHit == true)
                return;

            if(life <= 1){
                StartCoroutine(Hit());
                anim.SetTrigger("Death");//햄스터 기절 모션 연출
                 AudioManager.Instance.PlaySfx(AudioManager.Sfx.dead);
                //DeathSetting();
                //GameManager.instance.GameOver(); 해당 코드는 애니메이션 이벤트 트리거
            }
            else{
                StartCoroutine(Hit());
            }

          
        }
    }
    public void DeathSetting(){
         //캐릭터가 사망했을경우, trigger의 사이즈를 조정 -> 기절 연출이 땅에 붙게끔 조정

       
         // Offset 변경
             nowDead = true;//기절시 점프 막아두기
            col.offset = new Vector2(0f, 0.5f);

            // Size 변경
            col.size = new Vector2(1f, 4.5f); 

            GameManager.instance.hamster.jump.moveSpeed = 0;//이동 정지
            fallDownStar.gameObject.SetActive(true);
           
    }
   

    

    IEnumerator Hit(){
          AudioManager.Instance.PlaySfx(AudioManager.Sfx.col);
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
        if(GameManager.instance.hamster.nowDead == true)
            yield break;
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


    

