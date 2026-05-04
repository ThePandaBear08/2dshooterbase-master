using UnityEngine;

public class jumpcontroller : MonoBehaviour
{
    [SerializeField]
    float jumpforce = 2;

    [SerializeField]
    float speed = 3;

    [SerializeField]
    GameObject groundchecker;

    [SerializeField]
    LayerMask groundlayer;

    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        Vector2 movement = Vector2.right * inputX;
        transform.Translate(movement * speed * Time.deltaTime);
    }

    void FixedUpdate()
    {
        bool isgrounded = Physics2D.OverlapCircle(
            groundchecker.transform.position,
            .3f,
            groundlayer);
        if (Input.GetAxisRaw("Jump") > 0 && isgrounded == true)
        {

            Rigidbody2D dum = GetComponent<Rigidbody2D>();
            
            dum.AddForce(Vector2.up * jumpforce, ForceMode2D.Impulse);
        }
    }
}
