using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName ="TutorialData", menuName="Scriptable Objects/TutorialData")]
public class TutorialData : ScriptableObject
{
    public List<TutorialDatas> enemyTutorialDatas;
    public List<TutorialDatas> playerTutorialDatas;
}

[System.Serializable]
public class TutorialDatas
{
    [Header("イメージ")] public Sprite image;
    [Header("説明文")] public string Text;
    //[Header("どこのチュートリアルか")] public bool isEnemy;
}