using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadSC : MonoBehaviour
{
    [SerializeField] SceneSC sceneMN;
    [SerializeField] Slider loadSlide;
    [SerializeField] Text loadTips, curVersion;

    [Header("Variables")]
    private float loadSpd;
    private int curLoadCOunt;
    void Start()
    {
        curVersion.text = "v." + Application.version;
        curLoadCOunt = 0;
        sceneMN = GameObject.Find("GenMN").GetComponent<SceneSC>();
        loadSlide.value = 0;
        StartCoroutine(RunLoad());
        InvokeRepeating(nameof(OnUpdateTips), 0f, 3f);
    }
    IEnumerator RunLoad()
    {
        loadSpd = Random.Range(0.01f, 0.9f);
        if (loadSlide.value >= 1)
        {
            StopCoroutine(RunLoad());
            sceneMN.LoadScene(1);
        }
        yield return new WaitForSeconds(0.1f);
        loadSlide.value += loadSpd * Time.deltaTime * 10;
        StartCoroutine(RunLoad());
    }
    void OnUpdateTips()
    {
        curLoadCOunt++;
        switch (curLoadCOunt)
        {
            case 0:
                loadTips.text = "Don't forget to hatch Aliens";
                break;
            case 1:
                loadTips.text = "Collect poops to get coins";
                break;
            case 2:
                loadTips.text = "Poops may bring diamonds!!!";
                break;
            case 3:
                loadTips.text = "Get Player Datas";
                break;
            case 4:
                loadTips.text = "Checking Updates";
                break;
            case 5:
                loadTips.text = "YOLO!!!";
                curLoadCOunt = 0;
                break;
        }
    }
}
