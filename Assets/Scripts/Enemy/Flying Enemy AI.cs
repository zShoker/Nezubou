
using UnityEngine;

public class FlyingEnemyAI : BaseEnemyAI
{
    public override void Move(Vector2 direction)        //childrenmethod ‚È‚Ì‚Åoverride
    {
        rb.linearVelocity=direction*speed*100*Time.deltaTime;

        Flip(direction);
    }

    public void Flip(Vector2 direction)
    {
        if (direction.x < -0.1 && isFacingRight || direction.x > 0.1 && !isFacingRight)
        {
            isFacingRight = !isFacingRight;
            Vector2 ls = transform.localScale;
            ls.x *= -1;
            transform.localScale = ls;
        }
    }
}
