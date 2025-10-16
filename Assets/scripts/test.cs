using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test : MonoBehaviour
{
  // public Vector3 m_transform;
  // private Transform cannonTransform;
  // public Camera sceneCamera;
  // public float rotationSpeed = 180f;
    public float delay;
    public bool isActtack=false;
    public GameObject sword;
    // Start is called before the first frame update
    Animator anim;
    void Start()
    {
      // cannonTransform = GetComponent<Transform>();
      anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
      // m_transform = sceneCamera.ScreenToWorldPoint(Input.mousePosition);
      //
      // float angle = Mathf.Atan2(m_transform.y - cannonTransform.position.y, m_transform.x - cannonTransform.position.x) * Mathf.Rad2Deg - 90f;
      // Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle));
      // cannonTransform.rotation = Quaternion.RotateTowards(cannonTransform.rotation, targetRotation, rotationSpeed);
      if (Input.GetButtonDown("Fire1") && isActtack==false) {
        StartCoroutine(MyCoroutine());
      }
    }
    IEnumerator MyCoroutine(){
      isActtack = true;
      sword.GetComponent<sword>().isAnim=true;
      anim.SetTrigger("attack");
      yield return new WaitForSeconds(delay);
      isActtack = false;
    }
    public void AAA(){
      sword.GetComponent<sword>().isAnim=false;
    }
}
