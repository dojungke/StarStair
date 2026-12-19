using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StairButton : MonoBehaviour
{
    public string stairName;
    public TextMeshProUGUI stairNameText;
    public TextMeshProUGUI stairCostText;
    public Image stairImage;
    public StairData data;
    public TextMeshProUGUI stepNameText;
    public TextMeshProUGUI stepDescriptionText;
    public GameObject actionContent;
    List<ActionButton> actionList = new List<ActionButton>();
    public int nowStep = 0;

    public void ButtonSetting()
    {
        data = Resources.Load<StairData>($"StairData/{stairName}");
        if (data == null)
        {
            Debug.LogError($"StairData not found: StairData/{stairName}");
            return;
        }
        if (data.StepInfo == null || data.StepInfo.Count == 0)
        {
            Debug.LogError($"StairData has no steps: {stairName}");
            return;
        }

        nowStep = Mathf.Clamp(nowStep, 0, data.StepInfo.Count - 1);
        stairNameText.text = data.stairName;
        stairImage.sprite = data.Image;
        stepNameText.text = data.StepInfo[nowStep].stepName;
        stepDescriptionText.text = data.StepInfo[nowStep].stepDescription;
        stairCostText.text = $"{data.StepInfo.Count}";
        ActionSetting();
    }
    public void Clicked()
    {
        StairHandManager.Instance.StairSelect(stairName);
    }
    public void StepInfo(int select)
    {
        if (data == null && stairName != null) { ButtonSetting(); }
        if (data == null || data.StepInfo == null || data.StepInfo.Count == 0) return;

        nowStep += select;
        if (nowStep >= data.StepInfo.Count)
        {
            nowStep = data.StepInfo.Count - 1;
        }
        else if (nowStep < 0)
        {
            nowStep = 0;
        }
        stepNameText.text = $"{data.StepInfo[nowStep].stepName} ({nowStep + 1}/{data.StepInfo.Count})";
        stepDescriptionText.text = data.StepInfo[nowStep].stepDescription;
        ActionSetting();
    }
    void ActionSetting()
    {
        foreach (ActionButton actionButton in actionList)
        {
            Destroy(actionButton.gameObject);
        }
        actionList.Clear();
        if (data == null || data.StepInfo == null || data.StepInfo.Count == 0) return;

        foreach (StepAction action in data.StepInfo[nowStep].actions)
        {
            if (action.actionType == ActionType.Dummy ||
                action.actionType == ActionType.Move ||
                action.actionType == ActionType.PlayAnimation)
            {
                continue;
            }
            if (StairHandManager.Instance == null || StairHandManager.Instance.actionButtonPrefab == null || actionContent == null)
            {
                continue;
            }

            ActionButton newActionButton = Instantiate(StairHandManager.Instance.actionButtonPrefab, actionContent.transform).GetComponent<ActionButton>();
            if (newActionButton == null)
            {
                continue;
            }

            actionList.Add(newActionButton);
            newActionButton.ActionText.text = action.value;
            switch (action.actionType)
            {
                case ActionType.SingleAttack:
                    newActionButton.ActionImage.sprite = Resources.Load<Sprite>("Icons/Attack");
                    break;

                case ActionType.Quick:
                    newActionButton.ActionImage.sprite = Resources.Load<Sprite>("Icons/Quickless");
                    break;
            }
        }
    }
}
