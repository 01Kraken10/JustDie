using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class Enemy : MonoBehaviour
{
    public int hp;
    public int EnemyDamage;
    public bool View = false;
    public bool Bobmb;
    public bool isSimp;
    GameObject[] player;
    public float CD;
    public bool aaa;
    Rigidbody2D rb;
    public AIDestinationSetter aiDestinationSetter;
    public GameObject IsActtacked;
    public GameObject GoPoint;
    public float NormalSpeed;
    public float speed;
    // Start is called before the first frame update
    void Start()
    {
      player = GameObject.FindGameObjectsWithTag("Player");
      rb = GetComponent<Rigidbody2D>();
      aiDestinationSetter = GetComponent<AIDestinationSetter>();
    }

    // Update is called once per frame
    void Update()
    {
      transform.position = Vector3.MoveTowards(transform.position, GoPoint.transform.position, speed * Time.deltaTime);
      if (View) {
        speed = 0;
        aiDestinationSetter.enabled = true;
      }
      else if (!View){
        speed = NormalSpeed;
        aiDestinationSetter.enabled = false;
      }



      if(hp<=0){
        Destroy(gameObject);
      }
    }
    private void OnCollisionStay2D(Collision2D collider){
      if (collider.gameObject.name == "Player" && aaa == false) {
        if (isSimp) {
          StartCoroutine(MyCoroutine());
        }
        if (Bobmb) {
          Destroy(gameObject);
        }
      }
    }
    private void OnTriggerStay2D(Collider2D collider){
      if (collider.gameObject.tag == "sword" && collider.GetComponent<sword>().isAnim==false) {
        IsActtacked.SetActive(true);
      }
      if (collider.gameObject.name == "mainRoomB(Clone)") {
        GoPoint.GetComponent<GoPointScript>().MinYMaxX = GameObject.Find("minYmaxX_B").transform;
        GoPoint.GetComponent<GoPointScript>().MinXMaxY = GameObject.Find("minXmaxY_B").transform;
      }
      if (collider.gameObject.name == "mainRoomBL(Clone)") {
        GoPoint.GetComponent<GoPointScript>().MinYMaxX = GameObject.Find("minYmaxX_BL").transform;
        GoPoint.GetComponent<GoPointScript>().MinXMaxY = GameObject.Find("minXmaxY_BL").transform;
      }
      if (collider.gameObject.name == "mainRoomL(Clone)") {
        GoPoint.GetComponent<GoPointScript>().MinYMaxX = GameObject.Find("minYmaxX_L").transform;
        GoPoint.GetComponent<GoPointScript>().MinXMaxY = GameObject.Find("minXmaxY_L").transform;
      }
      if (collider.gameObject.name == "mainRoomLT(Clone)") {
        GoPoint.GetComponent<GoPointScript>().MinYMaxX = GameObject.Find("minYmaxX_LT").transform;
        GoPoint.GetComponent<GoPointScript>().MinXMaxY = GameObject.Find("minXmaxY_LT").transform;
      }
      if (collider.gameObject.name == "mainRoomR(Clone)") {
        GoPoint.GetComponent<GoPointScript>().MinYMaxX = GameObject.Find("minYmaxX_R").transform;
        GoPoint.GetComponent<GoPointScript>().MinXMaxY = GameObject.Find("minXmaxY_BR").transform;
      }
      if (collider.gameObject.name == "mainRoomRB(Clone)") {
        GoPoint.GetComponent<GoPointScript>().MinYMaxX = GameObject.Find("minYmaxX_RB").transform;
        GoPoint.GetComponent<GoPointScript>().MinXMaxY = GameObject.Find("minXmaxY_RB").transform;
      }
      if (collider.gameObject.name == "mainRoomRL(Clone)") {
        GoPoint.GetComponent<GoPointScript>().MinYMaxX = GameObject.Find("minYmaxX_RL").transform;
        GoPoint.GetComponent<GoPointScript>().MinXMaxY = GameObject.Find("minXmaxY_RL").transform;
      }
      if (collider.gameObject.name == "mainRoomT(Clone)") {
        GoPoint.GetComponent<GoPointScript>().MinYMaxX = GameObject.Find("minYmaxX_T").transform;
        GoPoint.GetComponent<GoPointScript>().MinXMaxY = GameObject.Find("minXmaxY_T").transform;
      }
      if (collider.gameObject.name == "mainRoomTB(Clone)") {
        GoPoint.GetComponent<GoPointScript>().MinYMaxX = GameObject.Find("minYmaxX_TB").transform;
        GoPoint.GetComponent<GoPointScript>().MinXMaxY = GameObject.Find("minXmaxY_TB").transform;
      }
      if (collider.gameObject.name == "mainRoomTR(Clone)") {
        GoPoint.GetComponent<GoPointScript>().MinYMaxX = GameObject.Find("minYmaxX_TR").transform;
        GoPoint.GetComponent<GoPointScript>().MinXMaxY = GameObject.Find("minXmaxY_TR").transform;
      }
    }
    private void OnTriggerEnter2D(Collider2D collider){
      if (collider.gameObject.tag == "sword" && collider.GetComponent<sword>().isAnim==false) {
        IsActtacked.SetActive(true);
      }
    }
    private void OnTriggerExit2D(Collider2D collider){
      if (collider.gameObject.tag == "sword") {
        IsActtacked.SetActive(false);
      }
    }
    public void TakeDamageEnemy(int damage){
      View = true;
      hp -= damage;
    }
    public void IsVeiw(){
      View = true;
    }
    public void IsntVeiw(){
      View = false;
    }
    IEnumerator MyCoroutine(){
      aaa = true;
      player[0].GetComponent<player>().TakeDamagePlayer(EnemyDamage);
      yield return new WaitForSeconds(CD);
      aaa = false;
    }
}
