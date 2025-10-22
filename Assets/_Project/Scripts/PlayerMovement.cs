using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    const string Horizontal = "Horizontal";
    const string Vertical = "Vertical";

    [SerializeField] private float _speed;

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        float horizontalMovement = Input.GetAxis(Horizontal) * Time.deltaTime * _speed;
        float verticalMovement = Input.GetAxis(Vertical) * Time.deltaTime * _speed;

        transform.Translate(horizontalMovement, 0, verticalMovement);
    }
}
