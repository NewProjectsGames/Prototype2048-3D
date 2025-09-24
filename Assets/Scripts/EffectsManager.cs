using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectsManager : MonoBehaviour {
    public static EffectsManager Instance;
    public GameObject prefabMergeCube;
    public GameObject prefabFxChangeColorScene;
    void Awake () {
        Instance = this;
    }
    // Start is called before the first frame update
    void Start () {

    }
    public void SpawnFxMergeCube (Vector3 pos) {
        GameObject gm = Instantiate (prefabMergeCube, pos, Quaternion.identity);
        Destroy (gm, 3);
    }
    public void SpawnFxChangeColor () {
        GameObject gm = Instantiate (prefabFxChangeColorScene);
        Destroy (gm, 3);
    }
    // Update is called once per frame
    void Update () {

    }
}