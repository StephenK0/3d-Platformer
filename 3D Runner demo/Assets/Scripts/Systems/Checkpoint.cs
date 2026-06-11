using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
  ISet<Collectible> collected; //The Collectible's that have been collected while this Checkpoint is active. 

  float timerValue;
  int scoreValue;

  void Start() {
    Save(0, 0);
  }

  public void ResetCollectibles() {
    foreach(Collectible c in collected) c.Show();
  }

  public void ResetTransform(Transform other) {
    CharacterController controller = other.GetComponent<CharacterController>(); //CharacterControllers's don't like being teleported, so we need to get and temporarily disable it. 
    controller.enabled = false;
    other.position = transform.position;
    other.rotation = transform.rotation;
    controller.enabled = true;
  }

  public float ResetTimer() {
    return timerValue;
  }

  public int ResetScore() {
    return scoreValue;
  }

  public void Add(Collectible c) {
    collected.Add(c);
  }

  public void Save(float time, int score) {
    timerValue = time;
    scoreValue = score;
    collected = new HashSet<Collectible>();
  }

  void OnTriggerEnter(Collider other) {
    PlayerStats player = other.gameObject.GetComponent<PlayerStats>();
    if(player != null) player.NextCheckpoint(this);
  }
}
