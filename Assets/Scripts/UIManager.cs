using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class UIManager : MonoBehaviour {
    public static UIManager Instance;

    [Header ("MainUI")]
    public Transform canvas;
    public GameObject mission;
    public Image missionIcon;
    public Image missionIconPanelWin;

    public Text score;
    public Text bestScore;

    [Header ("StartScreen")]
    public GameObject startScreen;
    [Header ("Win")]
    public GameObject panelNewCube;
    [Header ("Lose")]
    public GameObject panelLose;
    public Text scorePanel;
    public Text bestScorePanel;

    [Header ("Cubes")]
    public List<CubeUI> cubeUi;
    [Header ("Settings")]
    public GameObject panelSettings;
    public Image iconSound;
    public Image iconVibro;
    [HideInInspector] public bool isSound;
    [HideInInspector] public bool isVibro;
    public GameObject prefabFxText;
    [HideInInspector] public bool isActive;
    CubeUI currentMission;
    void Awake () {
        Instance = this;
    }
    // Start is called before the first frame update
    void Start () {

        GameManager.isPause = false;
        currentMission = cubeUi[0];
        if (!Data_LoaderController.HasKey ("Vibro")) {
            isVibro = true;
        } else {
            isVibro = Data_LoaderController.GetBool ("Vibro");
        }
        if (!Data_LoaderController.HasKey ("Sound")) {
            isSound = true;
        } else {
            isSound = Data_LoaderController.GetBool ("Sound");
        }
        SoundManager.Mute (!isSound);
        iconSound.gameObject.SetActive (isSound);
        iconVibro.gameObject.SetActive (isVibro);
        bestScore.text = "Best:" + Data_LoaderController.GetInt ("endScore").ToString ();
    }
    void Update () {
        if (!isActive) {
            if (Input.GetMouseButtonDown (0)) {
                IsPointerOverUIObject ();
            }
        }
    }
    public void IsPointerOverUIObject () {
        var s = EventSystem.current.currentSelectedGameObject;
        if (s == null) {
            // ui touched
            isActive = true;
            startScreen.SetActive (false);
            return;
        }

        isActive = false;
    }
    public void SpawnScoreFx (int score, Vector3 pos) {
        GameObject gm = Instantiate (prefabFxText, canvas);
        gm.GetComponent<Text> ().text = score.ToString ();
        gm.transform.SetAsFirstSibling ();
        //   pos.z = 0;
        gm.GetComponent<RectTransform> ().position = Camera.main.WorldToScreenPoint (pos);
        gm.transform.DOMoveY (gm.transform.position.y + 200, 1);
        gm.GetComponent<Text> ().DOFade (0, 1f).SetDelay (0.5f);
        Destroy (gm, 2);
    }
    public void CheckMission (int sc) {
        if (sc == currentMission.number) {
            missionIconPanelWin.sprite = currentMission.icon;
            Invoke ("NextMission", 0.5f);
            if (cubeUi[cubeUi.IndexOf (currentMission) + 1] != null) {
                currentMission = cubeUi[cubeUi.IndexOf (currentMission) + 1];
            }
        }
    }
    public void Lose () {
        GameManager.isPause = true;
        panelLose.SetActive (true);
        panelLose.transform.localScale = Vector3.zero;
        panelLose.transform.DOScale (1f, 0.5f).SetUpdate (true);
        scorePanel.text = GameManager.Instance.score.ToString ();
        int endScore = Data_LoaderController.GetInt ("endScore");
        if (GameManager.Instance.score > endScore) {
            bestScorePanel.text = GameManager.Instance.score.ToString ();
            Data_LoaderController.SetInt ("endScore", GameManager.Instance.score);
        } else {
            bestScorePanel.text = endScore.ToString ();
        }

        Time.timeScale = 0;
    }
    public void NextMission () {
        GameManager.isPause = true;
        panelNewCube.SetActive (true);
        panelNewCube.transform.localScale = Vector3.zero;
        panelNewCube.transform.DOScale (1f, 0.5f).SetUpdate (true);
        Time.timeScale = 0;
    }
    public void Reload () {
        GameManager.isPause = false;
        LevelManager.Instance.Reload ();
    }
     public void Continue () {
        GameManager.isPause = false;
        missionIcon.sprite = currentMission.icon;
        panelNewCube.SetActive (false);
 
        PalleteController.Instance.NextColor ();
        Time.timeScale = 1;
    }
    public void OpenSetting () {
        Time.timeScale = 0;
        panelSettings.SetActive (true);
        GameManager.isPause = true;
    }
    public void CloseSetting () {
        Time.timeScale = 1;
        panelSettings.SetActive (false);
        GameManager.isPause = false;
    }
    public void Sound () {
        isSound = !isSound;
        iconSound.gameObject.SetActive (isSound);
        SoundManager.Mute (!isSound);
        Data_LoaderController.SetBool ("Sound", isSound);
    }
    public void Vibro () {
        Debug.Log ("DDD");
        isVibro = !isVibro;
        Data_LoaderController.SetBool ("Vibro", isVibro);
        iconVibro.gameObject.SetActive (isVibro);
    }

}

[System.Serializable]
public class CubeUI {
    public int number;
    public Sprite icon;

}