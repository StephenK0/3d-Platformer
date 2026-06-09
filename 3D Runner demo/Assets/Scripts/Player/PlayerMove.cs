using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
  [SerializeField] private protected Transform cameraPosition;
  [SerializeField] private protected CharacterController controller;
  [SerializeField] private protected JumpStyle jump;

  [SerializeField] private protected float speed = 0.75f;
  [SerializeField] private protected float slide = 0.25f;
//[SerializeField] private protected float jumpStrength = -1;

  //How much downward motion is increased each grame. 
  [SerializeField] private protected float gravityStrength = -0.001f;

  //The maximum downward motion the player will experience. 
  [SerializeField] private protected float gravityCap = 0.1f;

  [SerializeField] private protected float xLookStrength = 0.1f;
  [SerializeField] private protected float yLookStrength = 0.1f;

  [SerializeField] private protected float verticalCameraMinClamp = -20;
  [SerializeField] private protected float verticalCameraMaxClamp = 80;

  //If a player gets a speed boost from jumping (depends on which implementation of JumpStyle is used) then it will only be applied if the player's speed is less than this 
  [SerializeField] private protected float jumpSpeedBoostMovementThreshold = 0.001f;

  //The signed vertical motion applied each frame at any given moment. 
  private protected float gravity = 0;

  //private protected double speedMultiplyer;
  
  private protected Vector3 movementDirection;
  private protected Vector3 slideDirection;

  void Start() {
    CheckComponents();
    Cursor.lockState = CursorLockMode.Locked;
  }

  void Update() {
    Vector3 jumpForce = jump.GetJump();
    gravity -= jumpForce.y;
    if(controller.isGrounded) jump.SetCanJump(true);
    Vector3 jumpSpeedBoost = new Vector3(jumpForce.x, 0, jumpForce.z);
    Debug.Log(movementDirection.sqrMagnitude / (speed*speed));
    if(movementDirection.sqrMagnitude < jumpSpeedBoostMovementThreshold * jumpSpeedBoostMovementThreshold * speed * speed) jumpSpeedBoost = Vector3.zero; //We make the speed boost zero if the player isn't already moving (or is moving under a certain threshold). 
    
    slideDirection = slideDirection * slide + (1-slide) * (movementDirection + jumpSpeedBoost);
    slideDirection.y = movementDirection.y; //Since we only want sliding to be applied based on xz movement. 
    controller.Move(transform.rotation * slideDirection);
    
    DoGravity();
  }

  void OnMove(InputValue inp) {
    Vector2 movementVector = inp.Get<Vector2>();

    movementDirection.x = movementVector.x * speed;
    movementDirection.z = movementVector.y * speed;
  }

  void OnLook(InputValue inp) {
    transform.Rotate(new Vector3(0, inp.Get<Vector2>().x * xLookStrength, 0));

    //Rotating the camera angle vertically is clamped. 
    float yRotation = inp.Get<Vector2>().y * yLookStrength;
    if(cameraPosition.eulerAngles.x - yRotation > verticalCameraMaxClamp) yRotation = cameraPosition.eulerAngles.x - verticalCameraMaxClamp;
    if(cameraPosition.eulerAngles.x - yRotation < verticalCameraMinClamp) yRotation = cameraPosition.eulerAngles.x - verticalCameraMinClamp;
    cameraPosition.RotateAround(transform.position, transform.rotation * Vector3.left, yRotation);
  }

  void OnJump(InputValue inp) {
    jump.SetJumpInput(true);
  }
  void OnStopJumping(InputValue inp) {
    jump.SetJumpInput(false);
  }

  void DoGravity() {
    gravity -= gravityStrength; 
    if(controller.isGrounded && gravity > 0) {
      gravity = 0;
    }
    if(gravity > gravityCap) gravity = gravityCap;
    movementDirection.y = -gravity;
  }
  
  //Checks whether all expected components were attached properly. Prints an error message for each missing. 
  void CheckComponents() {
    if(controller == null) controller = GetComponent<CharacterController>();
    if(controller == null) Debug.LogError("No CharacterController could be found attached to " + gameObject.name + ", and none was passed via a [SerializeField]!");

    if(jump == null) jump = GetComponent<JumpStyle>();
    if(jump == null) Debug.LogError("No JumpStyle could be found attached to " + gameObject.name + ", and none was passed via a [SerializeField]!");
  }

}
