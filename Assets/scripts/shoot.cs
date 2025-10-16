using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shoot : MonoBehaviour
{
    public GameObject bullet;
    public int cage;
    public Vector3 m_transform;
    public Camera sceneCamera;
    private Transform cannonTransform;
    public bool isActtack;
    public float delay;
    // Start is called before the first frame update
    void Start()
    {
      cannonTransform = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButton("Fire1") && cage>0 && isActtack == false) {
          StartCoroutine(MyCoroutine());
          cage--;
          Instantiate(bullet, transform.position, transform.rotation);
        }

    }
    IEnumerator MyCoroutine(){
      isActtack = true;
      yield return new WaitForSeconds(delay);
      isActtack = false;
    }
    void FixedUpdate(){
      m_transform = sceneCamera.ScreenToWorldPoint(Input.mousePosition);

      float angle = Mathf.Atan2(m_transform.y - cannonTransform.position.y, m_transform.x - cannonTransform.position.x) * Mathf.Rad2Deg - 90f;
      cannonTransform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
}
