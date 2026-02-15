using UnityEngine;

public class AsteroidMovement : MonoBehaviour
{
    private Vector3 direction;
    [SerializeField] private float speed = 10f;




    void Update()
    {
        transform.Translate(-this.transform.forward * speed * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.gameObject.CompareTag("Bullet"));
        if (collision.gameObject.CompareTag("Bullet"))
        { 
            Debug.Log("Entered collision");
            Destroy(gameObject);
        }
    }

}