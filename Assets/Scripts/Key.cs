using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    // Start is called before the first frame update
    void OnMouseDown() {
        Debug.Log("Click en " + gameObject.name);
    }
}
