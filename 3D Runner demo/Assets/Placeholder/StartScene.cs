using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneStart : MonoBehaviour
{
  [SerializeField] string scene;
  public void StartScene() {
    SceneManager.LoadScene(scene);
  }
}
