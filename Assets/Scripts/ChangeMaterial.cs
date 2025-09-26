using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeMaterial : MonoBehaviour
{
    public Material[] material;
    public GameEnding gameEnding;
	Renderer rend;
    // Start is called before the first frame update
    void Start()
    {
        rend = GetComponent<Renderer> ();
		rend.enabled = true;
        if (GameEnding.m_DeathTimes > 1)
        {
            rend.sharedMaterial = material[0];
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
