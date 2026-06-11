using System.Collections.Generic;
using UnityEngine;

/* 
 * Like a Checkpoint, but reaching it signals the end of the level, rather than a save point. 
 * Disables the player, and updates and enables the leaderboard menu. 
 */
public class Finishpoint : MonoBehaviour
{
  [SerializeField] GameObject leaderboard;

  [SerializeField] IList<Score> byCoin;
  [SerializeField] IList<Score> byTime;

  void Start() {
    byCoin = new List<Score>();
    byTime = new List<Score>();
  }
  void OnTriggerEnter(Collider other) {
    PlayerStats player = other.gameObject.GetComponent<PlayerStats>();
    if(player == null) return;

    byCoin.Add(player.Score);
    byTime.Add(player.Score);
    leaderboard.SetActive(true); //Show leaderboard
    other.gameObject.GetComponent<PlayerMove>().enabled = false; //Paralyze player
    player.enabled = false; //Paralyze score
  }
}
