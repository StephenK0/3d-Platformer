using UnityEngine;

/* 
 * A Collectible should call Collect(Collectible) when it's collected. This will make the current checkpoint aware of the new coin. 
 * If the player dies, the current checkpoint will re-awaken the coins, allowing them to be collected again. It will also give this script the information it needs to reset itself. 
 * If the player reaches another checkpoint, the old checkpoint will be 'Clear'-ed, meaning it won't remember the coins collected. 
 *
 * Note that I used the term "coin" as a shorthand for a collectible a few times in this script and also in this description. 
 */

//TODO: Remove Debug.Log()'s!

public class PlayerStats : MonoBehaviour
{
  [SerializeField] Checkpoint checkpoint;

  float timer;
  int coinCount; 

  public void Die() {
    checkpoint.ResetCollectibles();

    checkpoint.ResetTransform(transform);
    timer = checkpoint.ResetTimer();
    coinCount = checkpoint.ResetScore();
  }

  public void CollectCoin(Collectible coin) {
    checkpoint.Add(coin);
    coin.Hide();
    coinCount++;
  }

  void Update(){
    timer += Time.deltaTime;
    //TODO: Maybe update timer and coin UI here?
    Debug.Log("Score: " + coinCount);
    Debug.Log("Time: " + timer);
  }
  public float GetTimer() {
    return timer;
  }

  public int GetScoreCount() {
    return coinCount;
  }

  /// <summary>
  /// 	Called when the player reaches the next checkpoint. If the new Checkpoint is different from the current Checkpoint, the old Checkpoint is replaced by it. 
  /// </summary>
  /// <returns>
  /// 	A bool: True if the new checkpoint is distinct from the old checkpoint, and false otherwise. 
  /// </returns>
  /// <param name=next>  The new Checkpoint that this script should keep track of. The most recent Checkpoint reached by the player.  </param>
  /// <remarks>
  /// 	Note that if the two checkpoints are equal, it doesn't re-save. This keeps the Checkpoint from resetting itself unless it's actually a new checkpoint. 
  /// </remarks>
  public bool NextCheckpoint(Checkpoint next) {
    if(next.Equals(checkpoint)) return false;

    checkpoint = next;
    next.Save(timer, coinCount);
    return true;
  }

}
