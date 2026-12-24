using UnityEngine;

public interface IUnit
{
    public void Move(Vector2 direction);

    public void Jump();

    public void Look(Vector2 direction);
}
