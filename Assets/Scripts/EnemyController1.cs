using UnityEngine;

public class EnemyController1 : MonoBehaviour
{
    [SerializeField] private bool atras;
    [SerializeField] private float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        atras=true;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (transform.position.x >= 1.7f)
        {
            atras = true;
        }
        else if (transform.position.x <= -3.6f)
        {
            atras = false;
        }

        if (atras == true)
        {
            transform.position -= new Vector3(1, 0, 0) * speed * Time.deltaTime;
            transform.localScale=new Vector3(2,2,1);
        }
        else if (atras == false)
        {
            transform.position += new Vector3(1, 0, 0) * speed * Time.deltaTime;
            transform.localScale=new Vector3(-2,2,1);
        }
        
    }
}
