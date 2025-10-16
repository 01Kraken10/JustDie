using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class roomSpawner : MonoBehaviour
{
    public Direction direction;
    public enum Direction
    {
      Top,
      Bottom,
      Right,
      Left,
      None
    }

    public roomVariants variants;
    public int rand;
    public bool spavned = false;
    public float WaitTime = 1f;
    public int MaxRooms=1;
    public int RoomsNumber=0;
    // Start is called before the first frame update
    void Start()
    {
      variants = GameObject.FindGameObjectWithTag("rooms").GetComponent<roomVariants>();
      Destroy(gameObject, WaitTime);
      Invoke("Spawn", 0.1f);
    }

    // Update is called once per frame
    public void Spawn()
    {
      if (!spavned && RoomsNumber<=MaxRooms) {
        if (direction == Direction.Top) {
          rand = Random.Range(0, variants.TopRooms.Length);
          Instantiate(variants.TopRooms[rand], transform.position, variants.TopRooms[rand].transform.rotation);
          RoomsNumber+=1;
        }
        else if (direction == Direction.Right) {
          rand = Random.Range(0, variants.RightRooms.Length);
          Instantiate(variants.RightRooms[rand], transform.position, variants.RightRooms[rand].transform.rotation);
          RoomsNumber+=1;
        }
        else if (direction == Direction.Bottom) {
          rand = Random.Range(0, variants.BottomRooms.Length);
          Instantiate(variants.BottomRooms[rand], transform.position, variants.BottomRooms[rand].transform.rotation);
          RoomsNumber+=1;
        }
        else if (direction == Direction.Left) {
          rand = Random.Range(0, variants.LeftRooms.Length);
          Instantiate(variants.LeftRooms[rand], transform.position, variants.LeftRooms[rand].transform.rotation);
          RoomsNumber+=1;
        }
        spavned = true;
      }
    }
    private void OnTriggerStay2D(Collider2D other){
      if (other.CompareTag("roomPoint") && other.GetComponent<roomSpawner>().spavned) {
        Destroy(gameObject);
      }
    }

}
