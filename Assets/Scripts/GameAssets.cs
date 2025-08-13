using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameAssets : MonoBehaviour
{
    // Start is called before the first frame update
    public static GameAssets i; //just to make it easy its i, GameAssets.i


    private void Awake()
    {
        i = this;
    }


    public Sprite TestSprite;

    public GameObject foodPrefab;



}
