using Platformer;
using UnityEngine;
using UnityEngine.Android;

public class Hamster : MonoBehaviour
{

    private Rigidbody2D rb; // Rigidbody2D 컴포넌트
    Animator anim;
    public Transform coinPoint;
  

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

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
            GameManager.instance.GameOver();
        }
    }



}
    

