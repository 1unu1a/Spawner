using UnityEngine;

public class EnemyTypeA : EnemyBase
{
    private void Start()
    {
        GetComponent<Renderer>().material.color = Color.red;
    }
}