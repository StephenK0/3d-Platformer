using System.Collections.Generic;
using UnityEngine;
using TMPro;

/* 
 * Given a list of scores, displays them via a TMP_Text. 
 * TODO: Maybe add more flexibility to the text printed, and remove magic strings
 */
public class Leaderboard : MonoBehaviour
{
  [SerializeField] string pretext; //The line before you start listing scores. 
  [SerializeField] TMP_Text text; //The TMP_Text to display on. 

  //Displays the scores on the TMP_Text. 
  public void Display(List<Score> scores) {
    text.text = pretext;
    foreach(Score s in scores) {
      text.text += "\n" + s.Collected + " points, in " + s.Time + " seconds.";
    }
  }

  //Displays the scores on the TMP_Text. If any score matches the current, adds some extra decorative text to entry of the list to emphasize it. 
  public void Display(List<Score> scores, Score current) {
    text.text = pretext;
    foreach(Score s in scores) {
      string formattedScore = FormatText(s);
      if(s.Equals(current)) formattedScore += " [[NEW!]]";
      text.text += formattedScore;
    }
  }

  //The format used when printing scores. 
  string FormatText(Score score) {
    return "\n" + score.Collected + " points, in " + score.Time + " seconds.";
  }
}
