using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{
    public float speed;
    float speedX, speedY;
    public Rigidbody2D rb;
    public int PlayerHealth;
    public Camera sceneCamera;
    public Vector3 m_transform;
    private Transform cannonTransform;
    public GameObject[] invent;
    // Start is called before the first frame update
    void Start()
    {
      cannonTransform = GetComponent<Transform>();
      rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
      if (m_transform.x - cannonTransform.position.x > 0) {
        transform.localScale = new Vector3(-9, 9, 1);
      }
      if (m_transform.x - cannonTransform.position.x < 0) {
        transform.localScale = new Vector3(9, 9, 1);
      }
      if (Input.GetKey("1")) {
        closeAll();
        invent[0].SetActive(true);
        invent[0].GetComponent<sword>().isActtack = false;
      }
      if (Input.GetKey("2")) {
        closeAll();
        invent[1].SetActive(true);
        invent[1].GetComponent<sword>().isActtack = false;
      }
      if (Input.GetKey("3")) {
        closeAll();
        invent[2].SetActive(true);
        invent[2].GetComponent<shoot>().isActtack = false;
      }
      if (PlayerHealth<=0) {
        Destroy(gameObject);
      }
      m_transform = sceneCamera.ScreenToWorldPoint(Input.mousePosition);
    }
    void FixedUpdate(){
      speedX = Input.GetAxisRaw("Horizontal");
      speedY = Input.GetAxisRaw("Vertical");

      rb.velocity = new Vector2(speedX, speedY) * speed;
    }
    public void TakeDamagePlayer(int damage){
      PlayerHealth -= damage;
    }
    public void closeAll(){
      foreach (GameObject i in invent) {
        i.SetActive(false);
      }
    }
}
