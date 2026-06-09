using UnityEngine;

public class BasicJump : JumpStyle {
  
  [SerializeField] private protected float jumpStrength = 0.03f;
  [SerializeField] private protected float jumpBoost = 0.005f;

  private protected override Vector3 StartJump() {
    Debug.Log("Starting Jump!");
    return Vector3.up * jumpStrength;
  }
  private protected override Vector3 UpdateJump() {
    Debug.Log("Continuing Jump!");
    return Vector3.up * jumpBoost;
  }
  
  public override void SetJumpInput(bool jumping) {
    base.SetJumpInput(jumping);
    if(jumping == false) SetCanJump(false);
  }
}
