using System.Runtime.InteropServices;
using Unity.VisualScripting;
using UnityEngine;

public class ObjectReSetting : MonoBehaviour
{
    public enum Item { SeedParent, ComboCoint }

    public Item thisObject; // 변수명 오타 수정
    public GameObject[] seeds;
    public GameObject coin;


    private void Awake()
    {
        switch (thisObject){
            case Item.SeedParent:
                if (seeds == null || seeds.Length == 0)
                {
                    int childCount = transform.childCount; // 현재 오브젝트의 자식 개수 가져오기
                    seeds = new GameObject[childCount]; // 배열 크기 설정

                    for (int i = 0; i < childCount; i++)
                    {
                        seeds[i] = transform.GetChild(i).gameObject; // 자식 오브젝트 가져와서 배열에 추가
                    }
                }
                break;

            case Item.ComboCoint:
             coin = transform.GetChild(0).gameObject; // 자식 오브젝트 가져와서 배열에 추가
            break;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (GameManager.instance.isPaused)
            return; // 일시 정지 상태에서는 실행 안 함

        if (!collision.CompareTag("Area") )
            return; // 트리거를 벗어난 것이 "Area" 태그가 아니면 리턴

        switch (thisObject)
        {
            case Item.SeedParent:
                if (seeds != null && seeds.Length > 0) // 배열이 비어 있지 않은지 체크
                {
                    for (int i = 0; i < seeds.Length; i++)
                    {
                        seeds[i].SetActive(true);
                    }
                }
            break;

            case Item.ComboCoint:
                coin.SetActive(true);
            break;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision )
    {
        if (!collision.CompareTag("Area_Back") )
            return; // 트리거를 벗어난 것이 "Area_Back" 태그가 아니면 리턴

        if (!enabled) return; // 비활성화된 경우 즉시 리턴

            switch (thisObject)
            {
                case Item.ComboCoint:

                GameManager.instance.hamster.nowComboCount = 0;
                GameManager.instance.hamster.comboText.text = "";
                break;
            }
    }
}
