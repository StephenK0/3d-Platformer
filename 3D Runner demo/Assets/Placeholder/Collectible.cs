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
    private Vector3 collectibleSpawnPosition;

    private void Start()
    {
        collectibleSpawnPosition = transform.position;
    }

    // Test Show() and Hide().
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T) && gameObject.transform.position != collectibleSpawnPosition)
        {
            Show();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag.Equals("Player"))
        {
            Hide();
            other.gameObject.GetComponent<PlayerStats>().CollectCoin(this);
        }
    }

    //TODO!
    //This method will be called by a Checkpoint when the player dies, to make the coin visible and interactable again. 
    public void Show() 
    {
        gameObject.transform.position = collectibleSpawnPosition;
    }

    public void Hide() 
    {
        gameObject.transform.position = gameObject.transform.position + new Vector3(1000, 1000, 1000);
    }
}
