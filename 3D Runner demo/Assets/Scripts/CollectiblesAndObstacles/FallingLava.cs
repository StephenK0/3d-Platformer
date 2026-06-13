using System.Collections;
using UnityEngine;

public class FallingLava : MonoBehaviour
{

    [SerializeField] string playerTag = "Player";
    [SerializeField] float generateGap = 2.0f;

    private float time = 0.0f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag.Equals(playerTag))
        {
            Debug.Log("LAVA!");
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // Randomly generate lava.
        if (time > generateGap)
        {
            time = 0.0f;
            Instantiate(gameObject, new Vector3(Random.Range(-9, 0), 25, Random.Range(-5, 10)), Quaternion.identity);
        }

        if (gameObject.transform.position.y < 0)
        {
            Destroy(gameObject);
        }

        time += Time.deltaTime;
    }
}
