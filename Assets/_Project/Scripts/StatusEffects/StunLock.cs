using System.Collections.Generic;
using UnityEngine;

public class StunLock : MonoBehaviour
{
    [SerializeField] BallRig ball;

    readonly HashSet<object> activeStunSources = new();

    public bool IsStunned => activeStunSources.Count > 0;

    public void AddStun(object source)
    {
        bool wasStunned = IsStunned;
        activeStunSources.Add(source);

        if (!wasStunned && IsStunned)
            OnStunStateChanged(true);
    }

    public void RemoveStun(object source)
    {
        bool wasStunned = IsStunned;
        activeStunSources.Remove(source);

        if (wasStunned && !IsStunned)
            OnStunStateChanged(false);
    }

    void OnStunStateChanged(bool stunned)
    {
        if (stunned)
            ApplyStun();
        else
            ClearStun();
    }

    public void ClearStun()
    {
        activeStunSources.Clear();
        if (ball.PlayerLoadout != null)
            ball.PlayerLoadout.CurrentWeapon.SetStopWeapon(false);
        if (ball.EnemyLoadout != null)
            ball.EnemyLoadout.CurrentWeapon.SetStopWeapon(false);
    }

    public void ApplyStun()
    {
        if (ball.PlayerLoadout != null)
            ball.PlayerLoadout.CurrentWeapon.SetStopWeapon(true);
        if (ball.EnemyLoadout != null)
            ball.EnemyLoadout.CurrentWeapon.SetStopWeapon(true);
    }
}
