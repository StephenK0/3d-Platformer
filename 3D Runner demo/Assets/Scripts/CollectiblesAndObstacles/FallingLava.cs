using UnityEngine;

public class FallingLava : MonoBehaviour
{

    [SerializeField] string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag.Equals(playerTag))
        {
            Debug.Log("LAVA!");
            Destroy(other.gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // TODO: randomly generate falling lava.
    }
}
