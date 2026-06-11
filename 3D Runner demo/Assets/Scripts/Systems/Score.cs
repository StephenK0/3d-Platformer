using UnityEngine;

/*
 * Represents the time and the amount of Collectable's collected. 
 */

public class Score
{
  public int Collected { get; set; }
  public float Time { get; set; }

  public Score(int collected, float time) {
    Collected = collected;
    Time = time;
  }
}
