using System.Collections.Generic;
using UnityEngine;

/* 
 * Like a Checkpoint, but reaching it signals the end of the level, rather than a save point. 
 * Disables the player, and updates and enables the leaderboard menu. 
 * Actually, this script also keeps track of the highscores themselves. Maybe it could be split into separate scripts? 
 */
public class Finishpoint : MonoBehaviour
{

  [SerializeField] GameObject leaderboard;

  static List<Score> byCoin;
  static List<Score> byTime;

  [SerializeField] Leaderboard timed;
  [SerializeField] Leaderboard coins;

  [SerializeField] int howMany = 5;

  void Start() {
    if(byCoin == null || byTime == null) ClearHighscores();
  }

  public void ClearHighscores() {
    byCoin = new List<Score>();
    byTime = new List<Score>();
  }

  void OnTriggerEnter(Collider other) {
    PlayerStats player = other.gameObject.GetComponent<PlayerStats>();
    if(player == null) return;

    byCoin.Add(player.Score);
    byTime.Add(player.Score);
    FindHighscores(byCoin, new CompareByCollect());
    FindHighscores(byTime, new CompareByTime());

    leaderboard.SetActive(true); //Show leaderboard
    timed.Display(byTime, player.Score); //Update Leaderboard values.
    coins.Display(byCoin, player.Score); //Update Leaderboard values.

    other.gameObject.GetComponent<PlayerMove>().enabled = false; //Paralyze player
    player.enabled = false; //Paralyze score
  }

  void FindHighscores(List<Score> list, IComparer<Score> compareBy) {
    list.Sort(compareBy);
    while(list.Count > howMany) list.RemoveAt(list.Count - 1);
  }

  class CompareByTime : IComparer<Score> {
    public int Compare(Score lhs, Score rhs) {
      int result = lhs.Time.CompareTo(rhs.Time);
      if(result == 0) result = -1 * lhs.Collected.CompareTo(rhs.Collected);
      return result;
    }
  }

  class CompareByCollect : IComparer<Score> {
    public int Compare(Score lhs, Score rhs) {
      int result = -1 * lhs.Collected.CompareTo(rhs.Collected);
      if(result == 0) result = lhs.Time.CompareTo(rhs.Time);
      return result;
    }
  }
}
