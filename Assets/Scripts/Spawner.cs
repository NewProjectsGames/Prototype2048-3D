using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour {
    public static Spawner Instance;
    public GameObject prefabCube;
    public Transform posSpawn;
    void Awake () {
        Instance = this;
        Application.targetFrameRate = 60;
        Time.timeScale = 1f;
    }
    // Start is called before the first frame update
    void Start () {

    }

    // Update is called once per frame
    void Update () {

    }
    public void Spawn () {
        StartCoroutine (SpawnCaroutine ());
    }
    public IEnumerator SpawnCaroutine () {
        yield return new WaitForSeconds (0.5f);
        GameObject gm = Instantiate (prefabCube, posSpawn);
        gm.GetComponent<CubeController> ().InitColorOrNum (NumberController.Instance.GetRandomCubeNumber ());
    }
}