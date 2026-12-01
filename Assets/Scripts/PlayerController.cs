using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    private PlayerInput input;
    Rigidbody2D rb;
    [SerializeField] GameObject key;
    [SerializeField] float speed;
    [SerializeField] float jumpForce;
    [SerializeField] bool isGrounded;
    [SerializeField] public bool hasKey;
    [SerializeField] public Vector3 posicionInicial;
    private InputAction mover;
    private InputAction saltar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();
        mover = input.actions["Movement"];
        saltar = input.actions["Jump"];
        isGrounded=true;
        posicionInicial=transform.position;
        Physics2D.queriesStartInColliders = false;
    }

    // Update is called once per frame
    void Update()
    {
        Mover();
        if (isGrounded && saltar.WasPressedThisFrame())
        {
            Saltar();
        }
    }

    void FixedUpdate()
    {
        
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down);

        if (hit.collider != null && hit.distance<0.48f )   //comprobamos si estamos toncando el suelo
        {
            isGrounded=true;
        }
        
    }

    void Mover()
    {
        Vector2 direccion = mover.ReadValue<Vector2>();
        if (direccion.x < 0)
        {
            transform.localScale=new Vector3(-1,1,1);
        }
        else if (direccion.x>0)
        {
            transform.localScale=new Vector3(1,1,1);
        }
        rb.AddForce(direccion, ForceMode2D.Force);
    }
    void Saltar()
    {
        isGrounded=false;
        rb.AddForce(jumpForce*Vector2.up,ForceMode2D.Impulse);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Door" && hasKey)
        {
            Debug.Log("¡Has entrado en la puerta! :)");
            gameObject.SetActive(false);
        }
        else if (collision.gameObject.tag == "Door" && hasKey == false)
        {
            Debug.Log("Ves a buscar la llave y vuelve con ella");
        }
        if (collision.gameObject.tag == "Key")
        {
            Debug.Log("¡Has cogido la llave! :)");
            key.SetActive(false);
            hasKey=true;
        }
        if (collision.gameObject.tag == "Enemy")
        {
            Debug.Log("Te han matado los slimes :(");
            rb.linearVelocityX=0;
            rb.linearVelocityY=0;
            key.SetActive(true);
            hasKey=false;
            transform.position=posicionInicial;
        }
        if (collision.gameObject.tag == "Water")
        {
            Debug.Log("Te has caido al agua :(");
            rb.linearVelocityX=0;
            rb.linearVelocityY=0;
            key.SetActive(true);
            hasKey=false;
            transform.position=posicionInicial;
        }
    }
    
}
