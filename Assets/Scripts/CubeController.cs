using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Lofelt.NiceVibrations;
using UnityEngine;
public class CubeController : MonoBehaviour {
    public bool isStart;
    public int numberCube =2;
    public float multiplyForce;
    public float minDistance;
    public float maxDistance;
    Rigidbody rgb;
    Vector3 startPos;
    Vector3 endPos;
    bool isControll;

    public MeshRenderer number;

    public float lifeTime;
    bool isCheckLose;
    // Start is called before the first frame update
    void Start () {
        isControll = true;
        rgb = GetComponent<Rigidbody> ();
        lifeTime = Time.time;
        if (isStart) {
            isCheckLose = true;
            GameManager.Instance.AddCube (this);
            rgb.linearDamping = 1f;
            rgb.angularDamping = 0.3f;
        }
    }
    public void InitColorOrNum (CubeNumber b, bool isJump = false) {
        if (b != null) {
            number.material = b.materialNumber;
            number.material = b.materialNumber;
            numberCube = b.numberCube;
        }

        if (isJump) {
            rgb.linearDamping = 1f;
            rgb.angularDamping = 0.3f;
            SoundController.Instance.PlayUpgrade ();
            rgb.linearVelocity = Vector3.zero;
            EffectsManager.Instance.SpawnFxMergeCube (transform.position);
            // rgb.AddForce (-Vector3.forward * 100 + Vector3.up * 100);
            Debug.DrawLine (transform.position, GameManager.Instance.GetPosCube (numberCube, this), Color.green, 5);
            rgb.AddForce (GameManager.Instance.GetPosCube (numberCube, this) * 125 + Vector3.up * 125);
            // rgb.AddTorque (Vector3.up * 500);
            transform.DORotate (transform.eulerAngles + Vector3.up * 360, 0.5f, RotateMode.WorldAxisAdd);
            if (UIManager.Instance.isVibro) {
                HapticPatterns.PlayPreset(HapticPatterns.PresetType.HeavyImpact);
                HapticPatterns.PlayPreset(HapticPatterns.PresetType.HeavyImpact);

            }
            GameManager.Instance.AddScore (numberCube, transform.position);
        }
    }
    // Update is called once per frame

    bool isActive;
    public float timer;
    bool isClick;
    void Update () {
        if (!isActive) {
            if (!UIManager.Instance.isActive) {
                return;
            } else {
                isActive = true;
            }
            return;
        }
        if (GameManager.isPause) { return; }
        // if (rgb.velocity.magnitude <= 0.1f) {
        //     var targetRotation = Quaternion.LookRotation (Camera.main.transform.position - transform.position);
        //     transform.rotation = Quaternion.Slerp (transform.rotation, targetRotation, 3 * Time.deltaTime);
        // }
        if (rgb.linearVelocity.magnitude <= 1f) {
            if (!isControll) {
                if (timer == 0)
                    timer = Time.time;
                if (Time.time - timer >= 0.4f) {
                    rgb.linearDamping = 1f;
                    rgb.angularDamping = 0.3f;
                }
            }
        } else {
            timer = 0;
        }

        if (!isControll || isStart) {
            return;
        }
        if (Input.GetMouseButtonDown (0)) {

            startPos = Input.mousePosition;
            isClick = true;
        }

        if (Input.GetMouseButton (0)) {
            if (!isClick) {
                startPos = Input.mousePosition;
                isClick = true;
            }
            endPos = Input.mousePosition;
            var force = Vector3.zero;
            force = endPos - startPos;
            float dist = Vector3.ClampMagnitude (force, maxDistance).magnitude / 10f;
            if (dist <= minDistance) {
                return;
            }
            force.Normalize ();

            force.y = 0;
            if ((dist / 10f) <= minDistance) {
                Trajectory.Instance.Hide ();
                return;
            }
            dist = maxDistance / 10f;
            Trajectory.Instance.SetTrajectory (-Vector3.forward * multiplyForce * dist + force * multiplyForce * dist, dist);
        }
        if (Input.GetMouseButtonUp (0)) {
            Fire ();
            Trajectory.Instance.Hide ();
            isClick = false;
        }

    }
    void Fire () {
        var force = Vector3.zero;
        force = endPos - startPos;
        float dist = Vector3.ClampMagnitude (force, maxDistance).magnitude / 100f;
        // dist = Mathf.Clamp (dist, 0, maxDistance);
        if (dist <= minDistance) {
            return;
        }

        SoundController.Instance.PlaySlingShoot ();
        GameManager.Instance.AddCube (this);
        Spawner.Instance.Spawn ();
        force.Normalize ();
        Trajectory.Instance.Hide ();
        force.y = 0;
        dist = maxDistance / 100;
        rgb.AddForce (-Vector3.forward * multiplyForce * dist + force * multiplyForce * dist);
        isControll = false;
    }
    void OnTriggerEnter (Collider other) {
        if (other.tag == "CheckLose") {
            if (isCheckLose) {
                UIManager.Instance.Lose ();
            }
            isCheckLose = true;
        }
    }
    public bool isCollision;

    void OnCollisionEnter (Collision collisionInfo) {
        if (isCollision) {
            return;
        }

        if (rgb.linearVelocity.magnitude > 0.5) {
            //   SoundController.Instance.PlayHit ();
            if (UIManager.Instance.isVibro)
                HapticPatterns.PlayPreset(HapticPatterns.PresetType.LightImpact);

            //   HapticManager.TriggerImpactLight ();
        }

        if (collisionInfo.transform.tag == "Cube") {
            if (rgb.linearVelocity.magnitude > 0.5)
                SoundController.Instance.PlayHit ();
            CubeController other = collisionInfo.transform.GetComponent<CubeController> ();
            if (other.numberCube == numberCube) {
                if (lifeTime <= other.lifeTime) {
                    other.isCollision = true;
                    InitColorOrNum (NumberController.Instance.GetCubeNextNumber (numberCube), true);
                    GameManager.Instance.RemoveCube (other);
                    Destroy (other.gameObject);

                } else {
                    other.isCollision = true;
                    other.InitColorOrNum (NumberController.Instance.GetCubeNextNumber (numberCube), true);
                    GameManager.Instance.RemoveCube (this);
                    Destroy (gameObject);
                }
            }
            if (other)
                other.isCollision = false;
        } else if (collisionInfo.transform.tag == "Wall") {
            if (rgb.linearVelocity.magnitude > 0.5)
                SoundController.Instance.PlayHitWall ();
        }
    }
    void OnCollisionStay (Collision collisionInfo) {
        if (isCollision) {
            return;
        }
        if (collisionInfo.transform.tag == "Cube") {
            CubeController other = collisionInfo.transform.GetComponent<CubeController> ();
            if (other.numberCube == numberCube) {
                if (lifeTime <= other.lifeTime) {
                    other.isCollision = true;
                    InitColorOrNum (NumberController.Instance.GetCubeNextNumber (numberCube), true);
                    GameManager.Instance.RemoveCube (other);
                    Destroy (other.gameObject);

                } else {
                    other.isCollision = true;
                    other.InitColorOrNum (NumberController.Instance.GetCubeNextNumber (numberCube), true);
                    GameManager.Instance.RemoveCube (this);
                    Destroy (gameObject);
                }
            }
            if (other)
                other.isCollision = false;
        }
    }
}