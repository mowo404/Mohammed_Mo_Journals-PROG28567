using UnityEngine;

public class JumpPad : MonoBehaviour
{
    //value to control how high the player will jump
    private float bounce = 9f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //check the tag to if the player collided with jump pad...
        if (collision.gameObject.CompareTag("Player"))
        {
            //if true then make the player rigidbody bounce
            collision.gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * bounce, ForceMode2D.Impulse);
        }
    }
}
