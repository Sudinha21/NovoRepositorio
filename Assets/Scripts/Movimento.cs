using UnityEditor.Tilemaps;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private Rigidbody2D myRigidbody;

    private float horizontal;
    [SerializeField]
    private float movimentoSpeed;
    private bool facingRight;

    void Start()
    {
        //associando a variável ao componente Rigidbody
        myRigidbody = GetComponent<Rigidbody2D>();
        movimentoSpeed = 10;
        facingRight = true;
    }


    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");
        HandMovimento(horizontal);
    }

    private void FixedUpdate()
    {
        HandMovimento(horizontal);

        flip(horizontal);
    }

    void HandMovimento(float horizontal)
    {
        myRigidbody.linearVelocity = new Vector2(horizontal * movimentoSpeed, myRigidbody.linearVelocity.y);
        //Debug.Log(horizontal);

    }
    void flip(float horizontal)
    {
        if (horizontal > 0 && !facingRight || horizontal < 0 && facingRight)
        {
            facingRight = !facingRight;
            Vector2 theScale = transform.localScale;

            //theScale.x *= theScale.x * -1;
            theScale.x *= -1;
            transform.localScale = theScale;
            Debug.Log("o personagem virou");

        }


     
    }
    void OnCollisionEnter2D(Collision2D colisao)
    {
        Debug.Log(colisao.gameObject.name);
    }

    void OnCollisionExit2D(Collision2D colisao)
    {
        Debug.Log("Deixou de colidir com o objeto");
    }
    private void OnCollisionStay2D(Collision2D colisao)
    {
        Debug.Log("Player continua colidindo com o objeto");
    }
    

}
    