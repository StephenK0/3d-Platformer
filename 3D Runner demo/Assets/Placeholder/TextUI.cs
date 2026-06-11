using UnityEngine;
using TMPro;

public class TextUI : MonoBehaviour
{
  [SerializeField] TMP_Text text;
  [SerializeField] PlayerStats stats;

  // Update is called once per frame
  void Update()
  {
    text.text = "Score: " + stats.Score.Collected + "\nTime: " + stats.Score.Time;
  }
}
