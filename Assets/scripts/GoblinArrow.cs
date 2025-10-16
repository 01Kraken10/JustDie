using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoblinArrow : MonoBehaviour
{
    public int GoblinArrowForce;
    public float GoblinArrowSpeed;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
      transform.Translate(Vector2.up * GoblinArrowSpeed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D collider){
      if (collider.gameObject.tag == "Player") {
        collider.GetComponent<player>().TakeDamagePlayer(GoblinArrowForce);
        Destroy(gameObject);
      }
    }
}
