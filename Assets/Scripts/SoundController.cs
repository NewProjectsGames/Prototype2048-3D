using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundController : MonoBehaviour {
    public static SoundController Instance;
    public AudioClip hitSound;
    public AudioClip hitWallSound;
    public AudioClip upgradeCubeSound;
    public AudioClip slongshotSound;
    void Awake () {
        Instance = this;
    }
    // Start is called before the first frame update
    void Start () {

    }
    public void PlayHit () {
        SoundManager.PlaySFX (hitSound);
    }
    public void PlayHitWall () {
        SoundManager.PlaySFX (hitWallSound);
    }
    public void PlayUpgrade () {
        SoundManager.PlaySFX (upgradeCubeSound);
    }
    public void PlaySlingShoot () {
        SoundManager.PlaySFX (slongshotSound);
    }

    // Update is called once per frame
    void Update () {

    }
}