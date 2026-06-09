using UnityEngine;

public class LeapingJump : BasicJump {
  [SerializeField] private protected float speedBoost = 10;
//  private protected override Vector3 UpdateJump() {
//    Debug.Log("Continuing Jump!");
//    return Vector3.up * jumpBoost + Vector3.forward * speedBoost;
//  }
  private protected override Vector3 StartJump() {
    Debug.Log("Starting Jump!");
    return Vector3.up * jumpStrength + Vector3.forward * speedBoost;
  }
}
