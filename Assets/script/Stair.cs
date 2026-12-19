using System.Collections.Generic;
using UnityEngine;

public class Stair
{
    public string stairName;
    public StairData data;
    public Unit unit;
    public List<Step> steps = new List<Step>();
    public int nowStep;
    public Unit target;
    public void ascend()
    {
        if (steps == null || nowStep >= steps.Count) //계단 종료
        {
            if (unit != null)
            {
                unit.StairEnd();
                unit.nowStair = null;
            }
            Debug.Log("계단종료");
            steps?.Clear();
            steps = null;
            return;
        }
        if (unit == null || target == null)
        {
            Debug.LogWarning($"계단 실행 실패: {stairName}의 unit 또는 target이 없습니다.");
            if (unit != null)
            {
                unit.nowStair = null;
            }
            steps.Clear();
            return;
        }

        steps[nowStep].Quick(steps[nowStep].content.quick);
        Debug.Log($"{steps[nowStep].content.stepName}, {unit.name} -> {target.name}");
        steps[nowStep].ascend();
        if (unit.StairInfoButton != null)
        {
            unit.StairInfoButton.nowStep = nowStep;
            unit.StairInfoButton.StepInfo(0);
        }
    }
    public void stepSetting()
    {
        data = Resources.Load<StairData>($"StairData/{stairName}");
        if (data == null)
        {
            Debug.LogError($"StairData not found: StairData/{stairName}");
            return;
        }

        foreach (StepInfo step in data.StepInfo)
        {
            Step newStep = new Step();
            newStep.stair = this;
            newStep.content = step;
            steps.Add(newStep);
        }
    }
}
