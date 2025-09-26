using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class disappear : MonoBehaviour
{
    public GameEnding gameEnding;
    // Start is called before the first frame update
    void Start()
    {
        if (GameEnding.m_DeathTimes > 1)
        {
            GetComponent<Collider>().enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
