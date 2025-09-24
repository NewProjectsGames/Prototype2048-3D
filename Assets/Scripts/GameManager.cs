using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class GameManager : MonoBehaviour {
    public static GameManager Instance;
    public static bool isPause;
    public List<CubeController> cubeControllers = new List<CubeController> ();
    [HideInInspector] public int score;
    void Awake () {
        Instance = this;
    }
    public void AddCube (CubeController cube) {
        cubeControllers.Add (cube);
    }
    public void RemoveCube (CubeController cube) {
        cubeControllers.Remove (cube);
    }
    public Vector3 GetPosCube (int numbCube, CubeController cube) {
        Vector3 pos = -Vector3.forward;
        float dist;
        float minDist = 100;
        bool isFirst = true;
        foreach (var item in cubeControllers) {
            if (item) {
                if (item != cube) {
                    if (item.numberCube == numbCube) {
                        dist = Vector3.Distance (item.transform.position, cube.transform.position);
                        if (isFirst) {
                            minDist = dist;
                            isFirst = false;
                            pos = item.transform.position - cube.transform.position;
                        } else {
                            if (minDist < dist) {
                                pos = item.transform.position - cube.transform.position;
                                minDist = dist;
                            }
                        }
                    }
                }
            }
        }
        pos.y = 0;
        return pos;
    }
    public void AddScore (int sc, Vector3 pos) {

        score += sc;
        UIManager.Instance.CheckMission (sc);
        UIManager.Instance.SpawnScoreFx (sc, pos);
        UIManager.Instance.score.text = "Score:" + score.ToString ();
    }
}