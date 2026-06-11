using UnityEngine;

/* 
 * 
 * This is just a placeholder script, so that the rest of the code compiles. 
 * My plan PlayerStat.CollectCoin() would be called when a collectable is collected, which will cause the PlayerStat to update the coin count and checkpoints. 
 *
 * --Stephen
 *
 */


public class Collectible : MonoBehaviour
{
  bool show = true;
  
  //TODO!
  //This method will be called by a Checkpoint when the player dies, to make the coin visible and interactable again. 
  public void Show() { show = true; }

  public void Hide() { 
	  show = false; }
  
  void Update() {
    GetComponent<Renderer>().enabled = show;
  }

}
