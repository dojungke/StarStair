using System.Collections;
using System.Globalization;
using UnityEngine;

public class Step
{
    public Stair stair;
    public StepInfo content;
    public IEnumerator doActions()
    {
        stair.nowStep += 1;
        foreach (StepAction action in content.actions)
        {
            switch (action.actionType)
            {
                case ActionType.Dummy:
                    if (TryParseFloat(action.value, out float waitSeconds))
                    {
                        yield return new WaitForSeconds(waitSeconds);
                    }
                    break;
                case ActionType.SingleAttack:
                    if (TryParseFloat(action.value, out float damage))
                    {
                        stair.target.Hit(damage, stair.unit);
                    }
                    break;
                case ActionType.PlayAnimation:
                    Animator animator = stair.unit.GetComponent<Animator>();
                    if (animator != null)
                    {
                        animator.Play(action.value);
                    }
                    break;
                case ActionType.Move:
                    string[] forceValues = action.value.Split("/");
                    if (forceValues.Length >= 2 &&
                        TryParseFloat(forceValues[0], out float forceX) &&
                        TryParseFloat(forceValues[1], out float forceY))
                    {
                        Rigidbody2D rigidbody = stair.unit.GetComponent<Rigidbody2D>();
                        if (rigidbody != null)
                        {
                            rigidbody.AddForce(new Vector2(forceX * stair.unit.team, forceY));
                        }
                    }
                    break;
            }
        }
    }
    public virtual void ascend()
    {
        BattleManager.Instance.StartCoroutine(doActions());
    }
    public void Quick(string condition)
    {
        if (string.IsNullOrWhiteSpace(condition))
        {
            return;
        }

        string[] contents = condition.Split("/");
        if (contents.Length < 2 || !int.TryParse(contents[1], out int threshold))
        {
            Debug.LogWarning($"Invalid quick condition: {condition}");
            return;
        }

        switch (contents[0])
        {
            case "STR":
                if (stair.unit.STRength > threshold)
                {
                    stair.unit.quickMoveCount += 10;
                }
                break;

            case "HP":
                if (stair.unit.CONstitution > threshold)
                {
                    stair.unit.quickMoveCount += 10;
                }
                break;

            case "Dex":
                if (stair.unit.DEXterity > threshold)
                {
                    stair.unit.quickMoveCount += 10;
                }
                break;

            case "INT":
                if (stair.unit.INTelligence > threshold)
                {
                    stair.unit.quickMoveCount += 10;
                }
                break;
        }
    }

    private static bool TryParseFloat(string value, out float result)
    {
        if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
        {
            return true;
        }

        Debug.LogWarning($"Invalid step action value: {value}");
        return false;
    }
}
