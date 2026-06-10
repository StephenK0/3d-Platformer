using System.Collections;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{

    [SerializeField] GameObject point1;
    [SerializeField] GameObject point2;
    [SerializeField] float speed = 6f;
    [SerializeField] float delay = 0.25f;
    [SerializeField] GameObject movingPlatform;

    private Vector3 targetPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movingPlatform.transform.position = point1.transform.position;
        targetPosition = point2.transform.position;
        StartCoroutine(MovePlatform());
    }

    IEnumerator MovePlatform()
    {
        while (true)
        {
            while ((targetPosition - movingPlatform.transform.position).sqrMagnitude > 0.01f)
            {
                movingPlatform.transform.position = Vector3.MoveTowards(movingPlatform.transform.position, targetPosition, speed * Time.deltaTime);
                yield return null;
            }

            if (targetPosition == point1.transform.position)
            {
                targetPosition = point2.transform.position;
            } 
            else
            {
                targetPosition = point1.transform.position;
            }

            yield return new WaitForSeconds(delay);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
