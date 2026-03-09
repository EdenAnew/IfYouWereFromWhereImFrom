using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyArmy : Enemy
{
    public override void Setup()
    {
        base.Setup();
        base.lastKnownPosition = target.transform.position;
    }
}
