using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// チュートリアル用のマネージャー
/// </summary>

public class TutorialManager : MonoBehaviour
{
    [SerializeField]
    [Tooltip("エネミーのチュートリアルの説明枚数")]private int enemyTutorialPage;
    [SerializeField]
    [Tooltip("プレイヤーのチュートリアルの説明枚数")] private int playerTutorialPage;
    [SerializeField]
    [Tooltip("チュートリアル用のデータベース")] private TutorialData tutorialData;
    [SerializeField]
    [Tooltip("チュートリアル用の説明文")] private TextMeshProUGUI tutorialText;
    [SerializeField]
    [Tooltip("チュートリアルのページ番号表記")] private TextMeshProUGUI tutorialPage;
    [SerializeField]
    [Tooltip("チュートリアル用の画像")] private Image tutorialImage;
     

    private int currentPage; // 現在のページ
    private int prevPage; // 直前のページ

    private bool isEnemyTutorial; // エネミーのチュートリアル中ならtrue
    private bool isPlayerTutorial;// プレイヤーのチュートリアル中ならtrue

    private Image tutorialCurtain;// 背景を黒くするカーテン

    private float alpha; // 全体のアルファ値

    void Start()
    {
        tutorialCurtain = GetComponent<Image>();
        SetPlayMode();
        currentPage = 0;
        prevPage = 0;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            isEnemyTutorial = true;
            SetTutorialMode();
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            isEnemyTutorial = false;
            SetPlayMode();
        }


    }

    /// <summary>
    /// チュートリアルの説明文をセットする
    /// </summary>
    /// <param name="st"></param>
    private void SetText(string st)
    {
        tutorialText.text = st;
    }

    private void SetImage(Sprite sp)
    {
        tutorialImage.sprite = sp;
    }

    /// <summary>
    /// ボタンを押された時の処理
    /// </summary>
    /// <param name="en"></param>
    public void OnButtonPush(bool en)
    {
        if(en)
        {
            NextPage();
        }
        else
        {
            PrevPage();
        }
    }

    private void SetData(int i)
    {
        if(isEnemyTutorial&&i< tutorialData.enemyTutorialDatas.Count)
        {
            SetImage(tutorialData.enemyTutorialDatas[i].image);
            SetText(tutorialData.enemyTutorialDatas[i].Text);
        }
        else if(isPlayerTutorial)
        {
            SetImage(tutorialData.playerTutorialDatas[i].image);
            SetText(tutorialData.playerTutorialDatas[i].Text);
        }
    }

    /// <summary>
    /// チュートリアルに入った際の演出
    /// </summary>
    private void SetTutorialMode()
    {
        Image[] images = GetComponentsInChildren<Image>();
        TextMeshProUGUI[] texts= GetComponentsInChildren<TextMeshProUGUI>(); 


        foreach (Image image in images)
        {
            //Color color=image.color;
            //
            //alpha += 0.01f;
            //color.a = alpha;
            //
            //image.color = color;
            image.enabled = true;
        }
        foreach (TextMeshProUGUI text in texts)
        {
            text.enabled = true;
        }

        SetData(currentPage);

    }

    /// <summary>
    /// プレイシーンに戻る際の演出
    /// </summary>
    private void SetPlayMode()
    {
        Image[] images = GetComponentsInChildren<Image>();
        TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>();

        foreach (Image image in images)
        {
            //Color color = image.color;
            //
            //alpha -= 0.1f;
            //color.a = Mathf.Clamp01(alpha);
            //
            //image.color = color;
            image.enabled = false;
        }

        foreach (TextMeshProUGUI text in texts)
        {
            text.enabled = false;
        }

    }

    /// <summary>
    /// 次のページに進む際の演出
    /// </summary>
    private void NextPage()
    {
        if(isEnemyTutorial)
        {
            if(tutorialData.enemyTutorialDatas.Count>=currentPage)
            {
                currentPage++;
                SetData(currentPage);
            }
            else
            {
                SetPlayMode();
            }
        }
        else if (isPlayerTutorial)
        {
            if (tutorialData.playerTutorialDatas.Count > currentPage)
            {
                currentPage++;
                SetData(currentPage);
            }
            else
            {
                SetPlayMode();
            }
        }
    }
    /// <summary>
    /// 前のページに戻る際の演出
    /// </summary>
    private void PrevPage()
    {
        if (isEnemyTutorial)
        {
            if (0 < currentPage)
            {
                currentPage--;
                SetData(currentPage);
            }
        }
        else if (isPlayerTutorial)
        {
            if (0 < currentPage)
            {
                currentPage--;
                SetData(currentPage);
            }
        }
    }





}
