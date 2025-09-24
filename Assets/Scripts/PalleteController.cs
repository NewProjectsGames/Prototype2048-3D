using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
public class PalleteController : MonoBehaviour {
    public static PalleteController Instance;
    public List<Arena> arenas;

    void Awake () {
        Instance = this;
    }
    // Start is called before the first frame update
    void Start () {

    }

    // Update is called once per frame
    void Update () {
        // if (Input.GetKeyDown (KeyCode.Space)) {
        //     NextColor ();
        // }
    }
    public void NextColor () {
        foreach (var item in arenas) {
            item.countPallete++;
            if (item.countPallete == item.palletes.Count) {
                item.countPallete = 0;
            }
            int matId = 0;
            foreach (var itemMat in item.arenaObj.materials) {
                itemMat.DOColor (item.palletes[item.countPallete].materials[matId].color, 0.5f);
                matId++;
            }
            EffectsManager.Instance.SpawnFxChangeColor ();
            // DOVirtual.DelayedCall (0.5f, delegate {
            //     item.arenaObj.materials = item.palletes[item.countPallete].materials.ToArray ();

            // });
        }
    }
}

[System.Serializable]
public class Arena {
    public MeshRenderer arenaObj;
    public int countPallete;
    public List<Pallete> palletes;
}

[System.Serializable]
public class Pallete {
    public List<Material> materials;

}