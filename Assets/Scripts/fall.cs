using UnityEngine;

public class fall : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("fall"))
        {
            SoundManager.Instance.PlaySound2D("falling");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
