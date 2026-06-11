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

  public Score Score { get; private set; }

  private void Start() {
    Score = new Score(0, 0);
  }

  public void Die() {
    checkpoint.ResetCollectibles();

    checkpoint.ResetTransform(transform);
    Score.Collected = checkpoint.Score.Collected;
    Score.Time = checkpoint.Score.Time;
  }

  public void CollectCoin(Collectible coin) {
    checkpoint.Add(coin);
    coin.Hide();
    Score.Collected++;
  }

  void Update(){
    Score.Time += Time.deltaTime;
        //TODO: Maybe update timer and coin UI here?
        Debug.Log("Score: " + Score.Collected);
        Debug.Log("Time: " + Score.Time);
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
    next.Save(Score);
    return true;
  }

}
