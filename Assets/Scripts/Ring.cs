using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ring : MonoBehaviour
{
  public Transform ball;
  private GameManager gm;
  void Start()
  {
    gm = GameObject.FindObjectOfType<GameManager>();
  }

  // Update is called once per frame

  // void Update()
  // {
  //   if (transform.position.y + 11.5f >= ball.position.y)
  //   {
  //     Destroy(gameObject);
  //     gm.GameScore(25);
  //   }
  // }
  // void Update()
  // {
  //   if (ball.position.y < transform.position.y)
  //   {
  //     gm.GameScore(25);
  //     Destroy(gameObject);
  //   }
  // }
  void Update()
  {
    // Mesafe hesapla
    float distance = ball.position.y - transform.position.y;

    // Eğer top ring'in merkezinden 1 birim aşağıdaysa puan ver
    if (distance < -1f)
    {
      gm.GameScore(25);
      Destroy(gameObject);
    }
  }


}
