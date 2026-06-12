using System.Collections.Generic;
using UnityEngine;
using TMPro;

/* 
 * Given a list of scores, displays them via a TMP_Text. 
 */
public class Leaderboard : MonoBehaviour
{
  [SerializeField] string pretext;
  [SerializeField] TMP_Text text;
  public void Display(List<Score> scores) {
    text.text = pretext;
    foreach(Score s in scores) {
      text.text += "\n" + s.Collected + " points, in " + s.Time + " seconds.";
    }
  }
}
