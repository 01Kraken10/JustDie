using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoPointScript : MonoBehaviour
{
  public Transform MinYMaxX, MinXMaxY;
  public float MinX;
  public float MaxX;
  public float MinY;
  public float MaxY;
  private float XX, YY;
  public int delay;
  public bool isGo=true;
  public int MinDelay, MaxDelay;

  public void Update(){
    MinX = MinXMaxY.position.x;
    MaxY = MinXMaxY.position.y;
    MinY = MinYMaxX.position.y;
    MaxX = MinYMaxX.position.x;
    if (isGo==true) {
      StartCoroutine(MyCoroutineGo());
    }
  }
  IEnumerator MyCoroutineGo(){
    XX = Random.Range(MinX, MaxX);
    YY = Random.Range(MinY, MaxY);
    SpawnGoPoint();
    isGo = false;
    delay = Random.Range(MinDelay, MaxDelay);
    yield return new WaitForSeconds(delay);
    isGo = true;
  }
  public void SpawnGoPoint(){
    transform.position = new Vector2(XX, YY);
  }
}
