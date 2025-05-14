using UnityEngine;

public class EffectDestroy : MonoBehaviour
{
    public void destroy()
    {
        gameObject.SetActive(false);
    }
}
