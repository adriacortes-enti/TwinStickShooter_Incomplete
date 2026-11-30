using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyFinder : MonoBehaviour
{
    public List<Transform> enemies;
    public Transform plyr;
    float prevDist;

    private void Update()
    {
        prevDist = 10000000;

        if (enemies == null)
        {
            transform.position = plyr.position;
        }
        else
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                float dist = Vector3.Distance(enemies[i].transform.position, plyr.position);
                if (dist < prevDist)
                {
                    prevDist = dist;
                    transform.position = enemies[i].transform.position;
                }
            }
        }
        
    }
}
