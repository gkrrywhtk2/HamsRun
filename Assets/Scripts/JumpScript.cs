using UnityEngine;
using UnityEngine.UI;
using System.Collections;


public class JumpScript : MonoBehaviour
{
   [SerializeField] public float moveSpeed = 5f; // 이동 속도
         public float minJumpPower = 40f; // 최소 점프 파워
             public float maxJumpPower = 60f; // 최대 점프 파워
                 public float chargeRate = 5f; // 점프 충전 속도


        //점프 상태
    public bool isCharging = false; // 점프 충전 ~ 점프 직전
    public bool isJumping = false;//점프 충전 ~ 착지
    public bool nowflying = false;//점프 후 ~ 착지

    private float jumpCharge = 0f; // 점프 충전량
    private float silderCharge = 0;//슬라이드 표시 충전량, min점프량 땜시
    public bool automove = true;
  
    //게이지
    public Slider jumpSlider;//슬라이드 부모 오브젝트
    public Image sliderBack;//슬라이드 백그라운드 이미지
    public Image sliderFill;//슬라이드 FILL 이미지
    public Animator jumpSliderAnim;//슬라이드 연출

    private Rigidbody2D rb;
    private Animator anim;
    private bool jumpToken = false;

    //  
    public float coinVec;//100이 되면 코인 생성

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        coinVec = 0;
    }
      public void JumpSliderUpdate(){

    }

    private Coroutine holdCoroutine;

    public void SliderON()
    {
        // 코루틴 시작 (1초 후 isHolding = true)
        holdCoroutine = StartCoroutine(HoldRoutine());
       
    }

    public void SliderOFF()
    {
        // 손을 떼면 isHolding을 false로 설정하고, 코루틴 정지
        if (holdCoroutine != null)
        {
            StopCoroutine(holdCoroutine);
        }
       // isHolding = false;
        jumpSliderAnim.SetBool("Charge", false);
    }

    private IEnumerator HoldRoutine()
    {
        yield return new WaitForSeconds(0.2f); // 1초 대기
        if(!isCharging)//차지중이 아니라면 정지
            yield break;
       // isHolding = true; // 1초 후 true로 변경
         anim.SetBool("Ready", true);
        anim.SetBool("ReturnRun", false);
        jumpSliderAnim.SetBool("Charge", true);
         AudioManager.Instance.PlaySfx(AudioManager.Sfx.jumpCharge);
    }

    private void Update()
    {

        if(GameManager.instance.isPaused == true)
            return;
        
        if (!isCharging)
        {
            Move();
        }
        else{
            OnJumpCharge();
        }
    GlindGravty();
   // MakeCoin();
    
    }

    public void GlindGravty(){
        if(!anim.GetBool("Glind"))
            return;//글라인드 상태인지 확인

        if(rb.linearVelocityY > 0)
            return;//떨어지는중인지 확인
        
        bool oneTime = false;
        if(oneTime == false){
            oneTime = true;
            rb.gravityScale = 1;
        }
        
    }

    private void Move()
    {
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
        coinVec += Time.deltaTime;
    }

    // UI 버튼용 점프 시작
    public void OnJumpStart()
    {
        if(isJumping)
            return;
        if(nowflying == true)
            return;
        if(GameManager.instance.hamster.nowHit == true)
            return;
        isCharging = true;
        isJumping = true;
        jumpCharge = minJumpPower;
         jumpToken = true;   // ⭐ 토큰 발급

        // anim.SetBool("Ready", true); 점프 슬라이드와 함꼐 호출
        //anim.SetBool("ReturnRun", false);
        //Debug.Log("Jump charging started!");
    }

    // UI 버튼용 점프 충전
    public void OnJumpCharge()
    {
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

    // UI 버튼용 점프 수행
    public void OnJumpPerform()
    {
        if(GameManager.instance.hamster.nowDead == true)
            return;
        if(nowflying == true)
            return;
        if(GameManager.instance.hamster.nowHit == true)
            return;
        if (!jumpToken)
        {
            Debug.Log("🚫 유효하지 않은 터치 해제 ➔ 점프 수행 안 함");
            return;
        }
        
        
            isCharging = false;
            nowflying = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpCharge); // 점프 수행

            jumpCharge = 0f;
            silderCharge = 0f;
         // 점프 애니메이션 실행
           anim.SetBool("Ready", false);
           anim.SetBool("ReturnRun", false);
            anim.SetBool("Jump", true);
             AudioManager.Instance.PlaySfx(AudioManager.Sfx.jump);
      //  }
        Debug.Log("점프 수행");
    }
   

       /**자동 이동 삭제
       
    public void AutoMoveOnOff(){
        if(automove == true){
            automove = false;
            anim.SetBool("ReturnIdle", true);
             anim.SetBool("ReturnRun", false);
        }
        else{
            automove = true;
             anim.SetBool("ReturnRun", true);
             anim.SetBool("ReturnIdle", false);
        }
    }
    **/

    public void Glinding(){
        if(GameManager.instance.hamster.nowDead == true)
            return;
        if(nowflying == true){
            anim.SetBool("ReturnIdle", false);
            anim.SetBool("Glind", true);
        
        }
    }
    public void GlindingOff(){
        if(nowflying == true && anim.GetBool("Glind")){
            anim.SetBool("Glind", false);
            anim.SetBool("ReturnIdle", true);
            rb.gravityScale = 5;
        }
    }

    public void MakeCoin()
    {
            if(coinVec < 10)
                return;
         coinVec = 0;
         GameObject coin = GameManager.instance.poolManager.Get(0); // 풀에서 코인 가져오기
         coin.transform.position =GameManager.instance.hamster.coinPoint.position; // 코인 위치 설정
    }
  


    private bool wasGrounded = false;
    // private bool landedEffectPlayed = false;

private void FixedUpdate()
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
    jumpToken = false;   // ⭐ 착지 시 토큰 무조건 회수

    anim.SetBool("Glind", false);
    anim.SetBool("ReturnIdle", false);
    anim.SetBool("ReturnRun", true);
    anim.SetBool("Jump", false);

    rb.gravityScale = 5;

    JumpEffect();  // 착지 이펙트 (한 번만 실행)
    Debug.Log("✅ 착지!");
}


        public void SpeedUp(){
         //난이도 증가 함수
        // StartCoroutine(SpeedUpCorutine()); 시간에 따른 이동 속도 증가 삭제
            moveSpeed += 0.5f;
        }
        public void JumpEffect(){
            int effectnumber = 2;
            GameObject effct = GameManager.instance.poolManager.Get(effectnumber);
            effct.transform.position = GameManager.instance.hamster.jumpEffectPos.transform.position;
        }
      
   
}
