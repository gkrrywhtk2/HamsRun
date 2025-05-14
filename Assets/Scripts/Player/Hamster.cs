using System.Collections;
using TMPro;
using UnityEngine;

public class Hamster : MonoBehaviour
{
    [Header("게임 진행 상태")]
    public int distance;
    public int life;
    public bool nowDead = false;
    public bool nowHit;
    public int selectedHamsterID;

    [Header("콤보 시스템")]
    public int nowComboCount;
    public int maxComboCount;
    public int totalComboCount;
    public TMP_Text comboText;
    public Animator comboText_Anim;

    [Header("애니메이션 및 시각 효과")]
    private Animator anim;
    public RuntimeAnimatorController[] RAC;//런타임 햄스터
    private SpriteRenderer spr;
    public GameObject fallDownStar;

    [Header("충돌 및 이펙트 위치")]
    private CapsuleCollider2D col;
    public Transform coinPoint;
    public Transform jumpEffectPos;

    [Header("스크립트 참조")]
    public JumpScript jump;
    Rigidbody2D rb;

    void Start()
    {
        col = GetComponent<CapsuleCollider2D>();
        anim = GetComponent<Animator>();
        spr = GetComponent<SpriteRenderer>();
        jump = GetComponent<JumpScript>();
        rb = GetComponent<Rigidbody2D>();
    }
    public void HamsterFirstSetting()
    {
        //GameStart함수에서 실행, 햄스터 오브젝트와 관련된 초기 설정값을 여기에 넣어두자
        //0514추가 
       // rb.bodyType = RigidbodyType2D.Dynamic;//낙하 방지 해제
      //  rb.gravityScale = 0;
        life = 3;
        LifeCheak();
        jump.moveSpeed = 10;
        transform.position = new Vector3(-6.5f, 4, 0); // 햄스터 위치 조정
        rb.gravityScale = 5;
        //추가 종료
        fallDownStar.gameObject.SetActive(false);
        anim.SetBool("Ready", false);
        anim.SetBool("Revive", true);
        nowDead = false;
        nowComboCount = 0;
        maxComboCount = 0;
        totalComboCount = 0;
        comboText.text = "";
        anim.runtimeAnimatorController = RAC[selectedHamsterID];//지정된 햄스터로 변경
    }
    public void LateUpdate()
    {
        if (GameManager.instance.isPlay != true)
            return;
            
        int offset = 7;//보정값 
        distance = Mathf.FloorToInt(transform.position.x)+ offset; // 달린거리(M미터) 정수 변환
        FallCheak();
    }

    private void HandleCoinCollision(Collider2D other)
    {
        AudioManager.Instance.PlaySfx(AudioManager.Sfx.getCombo); //코인 획득 사운드
        nowComboCount++; // 현재 콤보 증가
        comboText.text = nowComboCount + " Combo!";// 텍스트 연출1
        comboText_Anim.SetTrigger("Up");// 텍스트 연출2

        //현재 콤보가 기존 최대 콤보보다 크면 업데이트
        if (nowComboCount > maxComboCount)
        {
            maxComboCount = nowComboCount;
        }
        
        totalComboCount++; //관계 없이 총 콤보수는 증가

        //코인 비활성화
        if(other.transform.parent != null){
            other.transform.parent.gameObject.SetActive(false);
        }
    }
    private void HandleSeedCollision(Collider2D other)
    {
        GameManager.instance.seedCounter++;//씨앗 증감
        AudioManager.Instance.PlaySfx(AudioManager.Sfx.getSeed, 0.2f);// 효과음

        //씨앗 비활성화
        other.gameObject.SetActive(false);
    }

    private void HandleEnemyCollision(Collider2D other)
    {
        //무적 처리
        if(nowHit == true)
            return;

        //체력 감소
        StartCoroutine(Hit());
        if(life <= 0){
            DeathSetting();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
            switch (other.tag)
        {
            case "Coin":
                HandleCoinCollision(other);
                break;
            case "Seed":
                HandleSeedCollision(other);
                break;
            case "Enemy":
                HandleEnemyCollision(other);
                break;
        }
    }

    public void DeathSetting()
    {
        nowDead = true;//기절시 점프 막아두기
        anim.SetBool("Revive", false);//다회차 플레이용
        anim.SetTrigger("Death");//햄스터 기절 모션 연출
        AudioManager.Instance.PlaySfx(AudioManager.Sfx.dead);//사운드
        GameManager.instance.hamster.jump.moveSpeed = 0;//이동 정지
        fallDownStar.gameObject.SetActive(true);//기절 연출 -> 연출 이후 애니메이터에서 dead이벤트 호출
    }

    IEnumerator Hit(){
        AudioManager.Instance.PlaySfx(AudioManager.Sfx.col);

        //피격 상태ON
        nowHit = true;

        //콤보 삭제
        nowComboCount = 0;
        comboText.text = "";

        //속도 일시적 하락
        float originspeed = jump.moveSpeed;
        jump.moveSpeed = 4;

        //life스프라이트 설정
        life += -1;
        LifeCheak();
        StartCoroutine(LifeAnimation_Hit());
        
        // 핸드폰 진동
        if (SystemInfo.supportsVibration)
        {
            Handheld.Vibrate();
        }

        //투명도 변경, 1초후 원색상 복구
        Color originalColor = spr.color;
        spr.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.5f);
        yield return new WaitForSeconds(1);
        if(nowDead != true){
            jump.moveSpeed = originspeed;
        }
        spr.color = originalColor;
        //-->여기까지

        //히트 이벤트 종료
        nowHit = false;
    }

    IEnumerator LifeAnimation_Hit()
    {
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

    public void LifeCheak()
    {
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

    public void FallCheak()
    {
        //낙하 조건 체크
        if(transform.position.y < -30){
                AudioManager.Instance.PlaySfx(AudioManager.Sfx.down);
            GameManager.instance.GameOver();
        }
    }
}


    

