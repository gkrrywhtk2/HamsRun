using UnityEngine;
using UnityEngine.Android;

public class Hamster : MonoBehaviour
{

    private Rigidbody2D rb; // Rigidbody2D 컴포넌트
    Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
    

    }

  
    private void FixedUpdate() {

        //Landing Platform
        if(rb.linearVelocity.y < 0){
        Debug.DrawRay(rb.position, Vector3.down, new Color(0,1,0));
        RaycastHit2D ray = Physics2D.Raycast(rb.position, Vector3.down, 2, LayerMask.GetMask("Block"));

        if(ray.collider != null){
            Debug.Log(ray.collider.gameObject.name + "");
            anim.SetBool("ReturnRun", true);
            GetComponent<JumpScript>().isJumping = false;
             GetComponent<JumpScript>().nowflying = false;
            }
            
        }
        }
       
    }
    

