using UnityEngine;

public class JumpScript : MonoBehaviour
{
   [SerializeField] private float moveSpeed = 5f; // 이동 속도
         public float minJumpPower = 40f; // 최소 점프 파워
             public float maxJumpPower = 60f; // 최대 점프 파워
                 public float chargeRate = 5f; // 점프 충전 속도

    private bool isCharging = false; // 점프 충전 상태

    private float jumpCharge = 0f; // 점프 충전량


    private Rigidbody2D rb;
    private Animator anim;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (!isCharging)
        {
            Move();
        }
    }

    private void Move()
    {
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }

    // UI 버튼용 점프 시작
    public void OnJumpStart()
    {
        isCharging = true;
        jumpCharge = minJumpPower;
         anim.SetBool("Ready", true);
        anim.SetBool("ReturnRun", false);

        Debug.Log("Jump charging started!");
    }

    // UI 버튼용 점프 충전
    public void OnJumpCharge()
    {
       if (isCharging)
        {
            jumpCharge += chargeRate * Time.deltaTime;
            jumpCharge = Mathf.Clamp(jumpCharge, 0, maxJumpPower); // 최대 점프 파워 제한
        }
    }

    // UI 버튼용 점프 수행
    public void OnJumpPerform()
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
}
