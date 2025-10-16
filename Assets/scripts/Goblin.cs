using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Goblin : MonoBehaviour
{
    public GameObject Player;
    public float distance;
    public float ViewDistance, ShootDistance;
    public bool isShoot;
    public float ShootCD;
    public GameObject Bow;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
      distance = Vector3.Distance(Player.transform.position, this.transform.position);
      if (distance <= ViewDistance) {
        gameObject.GetComponent<Enemy>().IsVeiw();
      }
      if (distance <= ShootDistance) {
        gameObject.GetComponent<Enemy>().speed=0;
        this.gameObject.GetComponent<Enemy>().IsntVeiw();
        if (isShoot==false) {
          StartCoroutine(GoblinShootCoroutine());
        }
      }
    }
    IEnumerator GoblinShootCoroutine(){
      isShoot = true;
      Bow.gameObject.GetComponent<GoblinBow>().GoblinShoot();
      yield return new WaitForSeconds(ShootCD);
      isShoot = false;
    }
}
