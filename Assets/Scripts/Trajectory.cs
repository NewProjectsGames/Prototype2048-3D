using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trajectory : MonoBehaviour {
    public static Trajectory Instance;
    public GameObject prefabChunkAim;
    public GameObject startPos;
    public int maxAimPoint;
    public float offset;
    public List<GameObject> aim;
    void Awake () {
        Instance = this;
    }
 
    public void Hide () {
        foreach (var item in aim) {
            Destroy (item);
        }
        aim.Clear ();
    }
    public void SetTrajectory (Vector3 dir, float dist) {
        Vector3 st = startPos.transform.position;
        foreach (var item in aim) {
            Destroy (item);
        }
        aim.Clear ();
        for (int i = 0; i <= 2; i++) {
            dir.Normalize ();
            RaycastHit hit;
            // Does the ray intersect any objects excluding the player layer
            if (Physics.Raycast (st, dir, out hit, Mathf.Infinity)) {

                Debug.DrawRay (st, dir * hit.distance, Color.yellow);
                var spacing = 0.2f;
                var distance = hit.distance;
                var howanyBalls = (int) (distance / spacing) + 1;
                var direction = dir;
                direction.y = 0;
                st.y = 0;
                for (int d = 0; d < howanyBalls; d++) {

                    GameObject gm = Instantiate (prefabChunkAim);
                    aim.Add (gm);
                    float newSpacing;
                    if (d == 0) {
                        newSpacing = spacing;
                    } else {
                        newSpacing = spacing * d;
                    }
                    if ((float) (d + 1) * 1.5f * (float) (i + 1) >= dist) {
                        return;
                    }
                    gm.transform.position = st + (direction * newSpacing);
                    Vector3 relativePos = dir - gm.transform.position;

                    // the second argument, upwards, defaults to Vector3.up
                    Vector3 targetPosition = new Vector3 (hit.point.x, gm.transform.position.y, hit.point.z);
                    // transform.LookAt (targetPosition);
                    gm.transform.LookAt (targetPosition);
                    // gm.transform.LookAt (hit.point, Vector3.up);
                    gm.transform.eulerAngles += Vector3.up * 90;

                }
                if (hit.collider.tag == "Cube") {
                    return;
                }
                st = hit.point;
                dir = Vector3.Reflect (dir, hit.normal);

            } else {
                //  Debug.DrawRay (startPos.transform.position, dir * 1000, Color.white);
                Debug.Log ("Did not Hit");
            }
        }

    }

}