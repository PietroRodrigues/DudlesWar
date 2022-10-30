using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreePositionsSet : MonoBehaviour
{

    [SerializeField] float raiz = 0;
    List<Transform> floresta = new List<Transform>();

    // Start is called before the first frame update
    void Start()
    {
        
        foreach (Transform arvore in this.transform)
        {   
            if(!floresta.Contains(arvore)){
                floresta.Add(arvore);
            }
        }
        

        foreach (Transform arvore in floresta)
        {
            arvore.localPosition = new Vector3(arvore.localPosition.x, arvore.localPosition.y - raiz ,arvore.localPosition.z);
        }

        Destroy(this);

    }

}
