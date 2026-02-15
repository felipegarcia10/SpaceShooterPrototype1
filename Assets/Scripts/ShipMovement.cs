using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShip : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float boundaryPadding = 0.5f;
    [SerializeField] public float speed = 5f;
    [SerializeField] public GameObject bullet;
    GameObject bulletClone;

    private Vector2 _moveVector;
    private float minX, maxX;
    private Camera mainCamera;

    void Start()
    {

        mainCamera = Camera.main;
        CalculateScreenBounds();
    }

    void Update()
    {
        transform.Translate(new Vector3(_moveVector.x, 0, 0) * moveSpeed * Time.deltaTime);

        //HandleMovement();
    }
    public void OnMove(InputValue value)
    {
        // Read the input value as a Vector2 (x, y)
        _moveVector = value.Get<Vector2>();
    }

    public void OnAttack(InputValue value)
    {
        bulletClone = Instantiate(bullet, this.transform.position, this.transform.rotation);
        

    }
    void HandleMovement()
    {

    }

    void CalculateScreenBounds()
    {
        Vector3 bottomLeft = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 bottomRight = mainCamera.ViewportToWorldPoint(new Vector3(1, 0, 0));

        minX = bottomLeft.x + boundaryPadding;
        maxX = bottomRight.x - boundaryPadding;
    }
}