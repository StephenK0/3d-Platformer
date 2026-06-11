using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
  ISet<Collectible> collectibles; //The Collectible's that have been collected while this Checkpoint is active. 

  public Score Score { get; private set; }

  void Start() {
    if(Score == null) Score = new Score(0, 0);
    Save(new Score(0, 0));
  }

  public void ResetCollectibles() {
    foreach(Collectible c in collectibles) c.Show();
  }

  public void ResetTransform(Transform other) {
    CharacterController controller = other.GetComponent<CharacterController>(); //CharacterControllers's don't like being teleported, so we need to get and temporarily disable it. 
    controller.enabled = false;
    other.position = transform.position;
    other.rotation = transform.rotation;
    controller.enabled = true;
  }

  public void Add(Collectible c) {
    collectibles.Add(c);
  }

  public void Save(Score score) {
    this.Score.Time = score.Time;
    this.Score.Collected = score.Collected;
    collectibles = new HashSet<Collectible>();
  }

  void OnTriggerEnter(Collider other) {
    PlayerStats player = other.gameObject.GetComponent<PlayerStats>();
    if(player != null) player.NextCheckpoint(this);
  }
}
