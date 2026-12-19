using UnityEngine;

public class Enemy2Li : Unit
{
    private Unit chaseTarget;

    public override void StairSelect()
    {
        string stair = "SwordAttack";
        Stair newStair = new Stair();
        newStair.stairName = stair;
        newStair.stepSetting();
        newStair.unit = this;
        nowStair = newStair;
        newStair.target = chaseTarget != null ? chaseTarget : BattleManager.Instance.PlayerUnitList[0];
        FaceTarget(newStair.target);

        if (StairInfoButton != null)
        {
            StairInfoButton.gameObject.SetActive(true);
            StairInfoButton.stairName = nowStair.stairName;
            StairInfoButton.nowStep = 0;
            StairInfoButton.ButtonSetting();
        }
    }
    public override void TurnStart()
    {
        base.TurnStart();

        if (BattleManager.Instance != null && BattleManager.Instance.beltScroll != null)
        {
            chaseTarget = BattleManager.Instance.beltScroll.FindNearestOpponent(this);
            FaceTarget(chaseTarget);
        }

        BattleManager.Instance.StartCoroutine(Walk());
    }
}
