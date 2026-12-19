using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StairHandManager : MonoBehaviour
{
    public static StairHandManager Instance { get; private set; }
    public GameObject stairButton;
    public GameObject targetMakerPrefab;
    public GameObject actionButtonPrefab;
    public List<StairButton> stairButtons = new List<StairButton>();
    public PlayerUnit caller;
    public Unit target;
    public string selectedStair = "";
    public TextMeshProUGUI targetSelectAnounceText;
    private GameObject targetMaker;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void HandSetting(PlayerUnit unit)
    {
        HandReset();
        BattleManager.Instance.TimeStop();
        caller = unit;
        foreach (var stair in unit.stairHand)
        {
            StairButton newStairButton = GameObject.Instantiate(stairButton, gameObject.transform).GetComponent<StairButton>();
            newStairButton.stairName = stair;
            stairButtons.Add(newStairButton);
            newStairButton.ButtonSetting();
        }
    }
    public void HandReset()
    {
        for (int i = 0; i < stairButtons.Count; i++)
        {
            Destroy(stairButtons[i].gameObject);
        }
        stairButtons.Clear();
    }
    public void StairSelect(string stair)
    {
        selectedStair = stair;
        HandReset();
        if (targetSelectAnounceText != null)
        {
            targetSelectAnounceText.gameObject.SetActive(true);
        }
    }
    public void TargetSelect(Unit unit)
    {
        if (selectedStair == "")
        {
            Debug.Log("지정된 사다리 없음");
            return;
        }
        if (unit == null)
        {
            Debug.LogWarning("선택된 대상이 없습니다.");
            return;
        }

        target = unit;
        if (targetMaker != null)
        {
            Destroy(targetMaker);
        }
        if (targetMakerPrefab != null)
        {
            targetMaker = Instantiate(targetMakerPrefab, target.transform);
        }
    }
    public void StairSellected()
    {
        if (selectedStair == "")
        {
            Debug.Log("지정된 사다리 없음");
            return;
        }
        if (caller == null)
        {
            Debug.LogWarning("계단을 사용할 유닛이 없습니다.");
            return;
        }
        if (target == null)
        {
            Debug.LogWarning("계단 대상이 없습니다.");
            return;
        }

        caller.FaceTarget(target);
        target.FaceTarget(caller);
        Debug.Log(selectedStair);
        Stair newStair = new Stair();
        newStair.stairName = selectedStair;
        newStair.target = target;
        newStair.stepSetting();
        if (newStair.steps.Count == 0)
        {
            Debug.LogWarning($"계단 데이터를 만들 수 없습니다: {selectedStair}");
            return;
        }

        BattleManager.Instance.TimeFlow();
        HandReset();
        newStair.unit = caller;
        caller.nowStair = newStair;
        caller.stairDeck.Remove(selectedStair);
        caller.stairHand.Remove(selectedStair);
        caller.usedStair.Add(selectedStair);
        selectedStair = "";
        if (targetMaker != null)
        {
            Destroy(targetMaker);
        }
        target = null;
        if (targetSelectAnounceText != null)
        {
            targetSelectAnounceText.gameObject.SetActive(false);
        }
        if (caller.StairInfoButton != null)
        {
            caller.StairInfoButton.gameObject.SetActive(true);
            caller.StairInfoButton.stairName = caller.nowStair.stairName;
            caller.StairInfoButton.nowStep = 0;
            caller.StairInfoButton.ButtonSetting();
        }
    }
}
