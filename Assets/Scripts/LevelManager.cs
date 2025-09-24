using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour {
    public static LevelManager Instance;

    void Awake () {
        if (Instance) {
            Destroy (gameObject);
            return;
        } else {
            Instance = this;
        }
    }
    // Start is called before the first frame update
    void Start () {

    }

    // Update is called once per frame
    void Update () {

    }
    public void Reload () {
        SceneManager.LoadScene (SceneManager.GetActiveScene ().name);
    }
}