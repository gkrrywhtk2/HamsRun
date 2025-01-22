using System.Runtime.CompilerServices;
using UnityEngine;

public class JumpScript : MonoBehaviour
{
   [SerializeField] private float moveSpeed = 5f; // 이동 속도
         public float minJumpPower = 40f; // 최소 점프 파워
             public float maxJumpPower = 60f; // 최대 점프 파워
                 public float chargeRate = 5f; // 점프 충전 속도

    private bool isCharging = false; // 점프 충전 상태
    public bool isJumping = false;//점프 상태

    private float jumpCharge = 0f; // 점프 충전량
    public bool automove = true;
    public bool nowflying = false;


    private Rigidbody2D rb;
    private Animator anim;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if(automove == true){
        if (!isCharging)
        {
            Move();
        }
        else{
            OnJumpCharge();
        }
    }
    else{
        if(isCharging){
            OnJumpCharge();
        }
        if(nowflying){
            Move();
        }
    }
       
    }

    private void Move()
    {
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }

    // UI 버튼용 점프 시작
    public void OnJumpStart()
    {
        if(isJumping)
            return;
        isCharging = true;
        isJumping = true;
        jumpCharge = minJumpPower;
         anim.SetBool("Ready", true);
        anim.SetBool("ReturnRun", false);
         anim.SetBool("ReturnIdle", false);
        Debug.Log("Jump charging started!");
    }

    // UI 버튼용 점프 충전
    public void OnJumpCharge()
    {

       if (isCharging)
        {
            jumpCharge += chargeRate * Time.deltaTime;
            jumpCharge = Mathf.Clamp(jumpCharge, 0, maxJumpPower); // 최대 점프 파워 제한
            Debug.Log("차지중");
        }
    }

    // UI 버튼용 점프 수행
    public void OnJumpPerform()
    {
          if (isCharging )
        {
            isCharging = false;
            nowflying = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpCharge); // 점프 수행
            Debug.Log(jumpCharge);
            jumpCharge = 0f;
         // 점프 애니메이션 실행
           anim.SetBool("Ready", false);
        }
        
    }
     private void FixedUpdate() {

        //Landing Platform
        if(rb.linearVelocity.y < 0){
        Debug.DrawRay(rb.position, Vector3.down, new Color(0,1,0));
        RaycastHit2D ray = Physics2D.Raycast(rb.position, Vector3.down, 2, LayerMask.GetMask("Block"));

        if(ray.collider != null){
            Debug.Log(ray.collider.gameObject.name + "");
           
            isJumping = false;
            nowflying = false;
                if(automove == true){
                    anim.SetBool("ReturnRun", true);
                }
                else{
                     anim.SetBool("ReturnIdle", true);
                }

            }
            
        }
        }
       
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
}
