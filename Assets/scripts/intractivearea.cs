using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class intractivearea : MonoBehaviour
{
    public scoreUIManager scoreUI;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collision col){
    
        if(col.gameObject.CompareTag("picableCube"))
        {

      Destroy(col.gameObject);
      scoreUI.AddPointandUpdateScore();
    }
    }
}
