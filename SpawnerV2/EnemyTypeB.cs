using UnityEngine;

public class EnemyTypeB : EnemyBase
{
    private void Start()
    {
        GetComponent<Renderer>().material.color = Color.blue;
    }
}