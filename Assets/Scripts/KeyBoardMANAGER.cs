using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyBoardMANAGER : MonoBehaviour
{
    public Key[] keys;
    public List<GameObject> aleatorio;

    // Start is called before the first frame update
    void Start()
    {
        keys = GameObject.FindObjectsOfType<Key>();
    //Seguir despues.
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
