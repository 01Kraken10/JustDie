using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sword : MonoBehaviour
{
    public int DiamondSwordDamage = 1;
    public Vector3 m_transform;
    private Transform cannonTransform;
    public Camera sceneCamera;
    public float rotationSpeed = 180f;
    public bool isActtack;
    public float delay;
    Animator anim;
    public bool isAnim=false;
    public float StunTime;
    // Start is called before the first frame update
    void Start()
    {
      cannonTransform = GetComponent<Transform>();
      anim = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
      m_transform = sceneCamera.ScreenToWorldPoint(Input.mousePosition);

      float angle = Mathf.Atan2(m_transform.y - cannonTransform.position.y, m_transform.x - cannonTransform.position.x) * Mathf.Rad2Deg - 90f;
      Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle));
      if (isAnim==false) {
        cannonTransform.rotation = Quaternion.RotateTowards(cannonTransform.rotation, targetRotation, rotationSpeed);
      }
    }
    private void OnTriggerStay2D(Collider2D collider){
      if (collider.gameObject.tag == "Enemy") {
        if (Input.GetButtonDown("Fire1") && isActtack == false) {
          StartCoroutine(MyCoroutine());
          collider.GetComponent<Enemy>().TakeDamageEnemy(DiamondSwordDamage);
          collider.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
          StartCoroutine(StunCoroutine());
          IEnumerator StunCoroutine(){
            yield return new WaitForSeconds(StunTime);
            collider.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
          }
        }
      }
    }
    IEnumerator MyCoroutine(){
      isActtack = true;
      yield return new WaitForSeconds(delay);
      isActtack = false;
    }

}
