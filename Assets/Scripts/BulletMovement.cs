using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    [SerializeField] public float speed = 10f;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(this.transform.forward * speed * Time.deltaTime);
    }
}
