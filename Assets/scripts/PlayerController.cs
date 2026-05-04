using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    float speed = 0.02f;

    [SerializeField]
    GameObject boltPrefab;

    float TimeSinceLastShot = 0;
    [SerializeField]
    float TimeBetweenShots = 0.2f;

    float currentHP = 0;
    [SerializeField]
    float maxHP = 3;

    [SerializeField]
    Slider HPSlider;

    void Start() {

        currentHP = maxHP;
        HPSlider.maxValue = maxHP;
        HPSlider.value = currentHP;
    }

    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        Vector2 movement = Vector2.right * inputX
        + Vector2.up * inputY;

        transform.Translate(movement * speed * Time.deltaTime);

        //--------------------------------------------------------------------------------------------------------
        //Skjuta
        //--------------------------------------------------------------------------------------------------------

        TimeSinceLastShot += Time.deltaTime;

        if (Input.GetAxisRaw("Fire1") > 0 && TimeSinceLastShot > TimeBetweenShots)
        {
            Instantiate(boltPrefab, transform.position, Quaternion.identity);
            TimeSinceLastShot = 0;
        }


    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            currentHP--;
            HPSlider.value = currentHP;

            if (currentHP <= 0)
            {
                print("GAME OVER");
                SceneManager.LoadScene("game over");
            }
        }
    }


}