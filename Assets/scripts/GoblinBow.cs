using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoblinBow : MonoBehaviour
{
  public GameObject m_transform;
  private Transform cannonTransform;
  Rigidbody2D rb;
  public GameObject ParentEnemy;
  public GameObject GoblinArrow;
  public Transform GoblinArrowPos;
    // Start is called before the first frame update
    void Start()
    {
      cannonTransform = GetComponent<Transform>();
      m_transform = GameObject.FindGameObjectWithTag("Player");
      rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
      if (ParentEnemy.GetComponent<Enemy>().View==true) {
        float angle = Mathf.Atan2(m_transform.transform.position.y - cannonTransform.position.y, m_transform.transform.position.x - cannonTransform.position.x) * Mathf.Rad2Deg - 90f;
        // Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle));
        cannonTransform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        // cannonTransform.rotation = Quaternion.RotateTowards(cannonTransform.rotation, targetRotation, rotationSpeed);
      }
      else{
        cannonTransform.rotation = Quaternion.Euler(new Vector3(0, 0, 90));
      }
    }
    public void GoblinShoot(){
      Instantiate(GoblinArrow, GoblinArrowPos.position, GoblinArrowPos.rotation);
    }
}
