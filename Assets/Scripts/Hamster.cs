using UnityEngine;
using UnityEngine.Android;

public class Hamster : MonoBehaviour
{
    public float moveSpeed = 5f; // 캐릭터의 자동 이동 속도
    public float maxJumpPower = 60f; // 최대 점프 파워
     public float minJumpPower = 40f; // 최소 점프 파워
    public float chargeRate = 5f; // 점프 충전 속도

    private Rigidbody2D rb; // Rigidbody2D 컴포넌트
    private bool isCharging = false; // 점프 충전 중인지 여부
    private float jumpCharge = 0f; // 점프 충전량
    Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // 자동 이동 (점프 충전 중이 아닐 때만 이동)
        if (!isCharging)
        {
            transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
        }

        // 점프 버튼 입력 처리
        if (Input.GetButtonDown("Jump"))
        {
            StartCharging();
        }
        if (Input.GetButton("Jump"))
        {
            ChargeJump();
        }
        if (Input.GetButtonUp("Jump"))
        {
            PerformJump();
        }
    }

    private void StartCharging()
    {
        if(!anim.GetBool("ReturnRun"))
            return;
        isCharging = true;
        jumpCharge = minJumpPower;
        // 기를 모으는 모션 애니메이션 실행
        anim.SetBool("Ready", true);
         anim.SetBool("ReturnRun", false);
        
    }

    private void ChargeJump()
    {
        if (isCharging)
        {
            jumpCharge += chargeRate * Time.deltaTime;
            jumpCharge = Mathf.Clamp(jumpCharge, 0, maxJumpPower); // 최대 점프 파워 제한
        }
    }

    private void PerformJump()
    {
        if (isCharging )
        {
            isCharging = false;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpCharge); // 점프 수행
            jumpCharge = 0f;

            // 점프 애니메이션 실행
           anim.SetBool("Ready", false);
        }
    }
    private void FixedUpdate() {

        //Landing Platform
        if(rb.linearVelocity.y < 0){
        Debug.DrawRay(rb.position, Vector3.down, new Color(0,1,0));
        RaycastHit2D ray = Physics2D.Raycast(rb.position, Vector3.down, 1, LayerMask.GetMask("Block"));
        if(ray.collider != null){
            anim.SetBool("ReturnRun", true);
            }
        }
        }
       
    }

