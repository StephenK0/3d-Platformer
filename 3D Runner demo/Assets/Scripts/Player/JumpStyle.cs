using UnityEngine;

public abstract class JumpStyle : MonoBehaviour
{
  private protected bool canJump = true;

  //Whether or not the player is recieving the input to jump. 
  private protected bool jumpingInput = false;

  private bool startingJump = false;

  //Sets whether the player has met the conditions to jump. For example, a player might lose their ability to jump after hitting an enemy or running into a wall. They might regain the ability to jump after a certain cooldown, or after hitting the ground. 
  public void SetCanJump(bool jump) {
    canJump = jump;
  }
  
  //Sets whether the input to jump is being held. If called with 'true,' GetJump() will return StartJump() instead of UpdateJump() next time it's called. 
  public virtual void SetJumpInput(bool jumping) {
	  Debug.Log("Set jumping to " + jumping);
    jumpingInput = jumping;
    if(canJump && jumping) startingJump = true;
  }

  //Updates the jump by one frame. Returns a vector3 whose xz components should be added to the body as motion, and whose y component should be added to the body as vertical acceleration. 
  public Vector3 GetJump() {
    if(!canJump || !jumpingInput) return new Vector3(0, 0, 0);
    if(startingJump) {
      startingJump = false;
      return StartJump();
    }
    return UpdateJump();
  }

  private protected abstract Vector3 StartJump();
  private protected abstract Vector3 UpdateJump();
}
