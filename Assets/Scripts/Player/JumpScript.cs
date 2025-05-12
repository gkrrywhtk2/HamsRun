using UnityEngine;
using UnityEngine.UI;
using System.Collections;


public class JumpScript : MonoBehaviour
{
    [Header("이동 및 점프 파라미터")]
    public float moveSpeed = 5f;        // 이동 속도
    public float minJumpPower = 40f;                     // 최소 점프 파워
    public float maxJumpPower = 60f;                     // 최대 점프 파워
    public float chargeRate = 5f;                        // 점프 충전 속도
    private float jumpCharge = 0f;                       // 점프 충전량
    private float silderCharge = 0f;                     // 슬라이더 충전 보정용

    [Header("점프 상태 플래그")]
    public bool isCharging = false;   // 점프 충전 중
    public bool isJumping = false;    // 점프 시작 후 착지 전까지
    public bool nowflying = false;    // 공중에 있는 상태
    private bool jumpToken = false;   // 점프 허용 여부

    [Header("자동 이동")]
    public bool automove = true;

    [Header("슬라이더 UI")]
    public Slider jumpSlider;             // 점프 슬라이더
    public Image sliderBack;              // 슬라이더 배경 이미지
    public Image sliderFill;              // 슬라이더 채우기 이미지
    public Animator jumpSliderAnim;       // 슬라이더 애니메이션

    [Header("컴포넌트 참조")]
    private Rigidbody2D rb;
    private Animator anim; 

    [Header("코루틴")]
    private Coroutine holdCoroutine;// 점프 게이지 슬라이더 오브젝트용

    [Header("착지 감지")]
    private bool wasGrounded = false;

    private void Start()
    {
        Init();
    }
    private void Init()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    

    private void Update()
    {
        if(GameManager.instance.isPaused == true)
            return;
        
        if (!isCharging)
        {
            Move();
        }
        else
        {
            OnJumpCharge();
        }

        GlindGravty();   
    }
    
    public void SliderON()
    {
        // 코루틴 시작 (1초 후 isHolding == true)이면 점프 게이지 오브젝트 연출 
        holdCoroutine = StartCoroutine(HoldRoutine());
    }

    public void SliderOFF()
    {
        // 손을 떼면 isHolding을 false로 설정하고, 코루틴 정지
        if (holdCoroutine != null)
        {
            StopCoroutine(holdCoroutine);
        }
        jumpSliderAnim.SetBool("Charge", false);
    }

    private IEnumerator HoldRoutine()
    {
        yield return new WaitForSeconds(0.2f); // 1초 대기
        if(!isCharging)//차지중이 아니라면 정지
            yield break;
        
        anim.SetBool("Ready", true);
        anim.SetBool("ReturnRun", false);
        jumpSliderAnim.SetBool("Charge", true);
        AudioManager.Instance.PlaySfx(AudioManager.Sfx.jumpCharge);
    }

    public void GlindGravty()
    {
        //글라이드 중력 보정
        if(!anim.GetBool("Glind"))
            return;//글라인드 상태가 아니면 리턴

        if(rb.linearVelocityY > 0)
            return;//점프
        
        bool oneTime = false;
        if(oneTime == false){
            oneTime = true;
            rb.gravityScale = 1;
        }
    }

    private void Move()
    {
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }

    public void OnJumpStart()
    {
        //점프 터치 이벤트 변수 세팅

        if(isJumping)
            return;
        if(nowflying == true)
            return;
        if(GameManager.instance.hamster.nowHit == true)
            return;

        isCharging = true;
        isJumping = true;
        jumpCharge = minJumpPower;
        jumpToken = true;   
    }

    public void OnJumpCharge()
    {
        //차지중
        if(GameManager.instance.hamster.nowDead == true)
            return;
        
        if (isCharging)
        {
            jumpCharge += chargeRate * Time.deltaTime;
            silderCharge += chargeRate * Time.deltaTime;
            jumpCharge = Mathf.Clamp(jumpCharge, 0, maxJumpPower); // 최대 점프 파워 제한
            silderCharge = Mathf.Clamp(silderCharge, 0, maxJumpPower); // 최대 점프 파워 제한
            jumpSlider.value = silderCharge/(maxJumpPower - minJumpPower);//슬라이드 게이지
        }
    }
    
    public void OnJumpPerform()
    {
        //터치 땟을 때 점프 수행
        if(GameManager.instance.hamster.nowDead == true)
            return;
        if(nowflying == true)
            return;
        if(GameManager.instance.hamster.nowHit == true)
            return;
        if (!jumpToken)
        {
            //Debug.Log("🚫 유효하지 않은 터치 해제 ➔ 점프 수행 안 함");
            return;
        }
        
        //변수 설정
        isCharging = false;
        nowflying = true;

        //점프 수행
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpCharge);


        //점프 후 변수 초기화
        jumpCharge = 0f;
        silderCharge = 0f;

        //점프 애니메이션 및 사운드
        anim.SetBool("Ready", false);
        anim.SetBool("ReturnRun", false);
        anim.SetBool("Jump", true);
        AudioManager.Instance.PlaySfx(AudioManager.Sfx.jump);
    }

    public void Glinding()
    {
        if(GameManager.instance.hamster.nowDead == true)
            return;

        if(nowflying == true)
        {
            anim.SetBool("ReturnIdle", false);
            anim.SetBool("Glind", true);
        }
    }
    public void GlindingOff()
    {
        if(nowflying == true && anim.GetBool("Glind"))
        {
            anim.SetBool("Glind", false);
            anim.SetBool("ReturnIdle", true);
            rb.gravityScale = 5;
        }
    }
    private void FixedUpdate()
    {
        LandingUpdate();
    }

    private void LandingUpdate()
    {
        // 항상 바닥 체크
        RaycastHit2D ray = Physics2D.Raycast(rb.position, Vector2.down, 1.5f, LayerMask.GetMask("Block"));
        bool isGrounded = ray.collider != null;

        // 상태 변화 감지
        if (!wasGrounded && isGrounded)
        {
            // 공중 → 착지
            OnLanding();
        }
        else if (wasGrounded && !isGrounded)
        {
            // 바닥 → 공중 (점프 시작)
        }

        wasGrounded = isGrounded;  // 상태 갱신
    }

    private void OnLanding()
    {
        isJumping = false;
        nowflying = false;
        jumpToken = false;  // 착지 시 토큰 무조건 회수

        anim.SetBool("Glind", false);
        anim.SetBool("ReturnIdle", false);
        anim.SetBool("ReturnRun", true);
        anim.SetBool("Jump", false);

        rb.gravityScale = 5;

        JumpEffect(); // 착지 이펙트 (한 번만 실행)
        //Debug.Log("✅ 착지!");
    }


    public void SpeedUp()
    {
        //난이도 증가 함수
        moveSpeed += 0.5f;
    }
    public void JumpEffect()
    {
        int effectnumber = 2;
        GameObject effct = GameManager.instance.poolManager.Get(effectnumber);
        effct.transform.position = GameManager.instance.hamster.jumpEffectPos.transform.position;
    }
}
