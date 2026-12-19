using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerUnit : Unit
{
    public List<string> stairDeck = new List<string>();
    public List<string> stairHand = new List<string>();
    public List<string> usedStair = new List<string>();
    public List<string> unUsedStair = new List<string>();

    public override void TurnStart()
    {
        base.TurnStart();
        HandDraw();
        BattleManager.Instance.StartCoroutine(Walk());
    }
    public override void StairSelect()
    {
        if (GameManager.Instance != null && GameManager.Instance.quickBattle)
        {
            Unit nearestTarget = BattleManager.Instance.beltScroll != null
                ? BattleManager.Instance.beltScroll.FindNearestOpponent(this)
                : null;
            if (nearestTarget != null && stairHand.Count > 0)
            {
                StairHandManager.Instance.caller = this;
                StairHandManager.Instance.selectedStair = stairHand[0];
                StairHandManager.Instance.target = nearestTarget;
                StairHandManager.Instance.StairSellected();
                return;
            }
        }

        BattleManager.Instance.TimeStop();
        StairHandManager.Instance.HandSetting(this);
    }
    public void HandDrow()
    {
        HandDraw();
    }
    public void HandDraw()
    {
        while (stairHand.Count < INTelligence / 2)
        {
            if (unUsedStair.Count == 0)
            {
                unUsedStair = stairDeck
                    .Where(stair => !stairHand.Contains(stair) && !usedStair.Contains(stair))
                    .ToList();
            }

            int unUsedStairCount = unUsedStair.Count;
            if (unUsedStairCount > 0)
            {
                int selectedIndex = Random.Range(0, unUsedStairCount);
                stairHand.Add(unUsedStair[selectedIndex]);
                unUsedStair.RemoveAt(selectedIndex);
            }
            else if (HandSuffle())
            {
                int selectedIndex = Random.Range(0, unUsedStair.Count);
                stairHand.Add(unUsedStair[selectedIndex]);
                unUsedStair.RemoveAt(selectedIndex);
            }
            else { Debug.Log("모든 스킬 사용가능"); break; }
        }
    }
    public bool HandSuffle()
    {
        if (usedStair.Count > 0)
        {
            unUsedStair = new List<string>(usedStair);
            usedStair.Clear();
            return true;
        }
        return false;
    }
}
public abstract class Unit : MonoBehaviour
{
    public int team = 1;
    public int CONstitution; //체력: 수치*10 만큼 최대체력 제공
    public int STRength; //근력: 수치*10% 만큼 피해량 제공
    public int DEXterity; //민첩: 10이상 일시 턴마다 수치*0.1 만큼 추가 행동 제공
    public int INTelligence; //지능: 수치*0.5 만큼 계단 패 제공
    public float hp; //현제체력
    public int quickMoveCount = 0;
    public Stair nowStair = null;
    public HpBar hpBar;
    public StairButton StairInfoButton;
    public int bonusActionCount = 0;
    public float beltMoveDistance = 1.5f;
    protected BeltScrollManager beltScroll;
    private float baseScaleX;
    private void Awake()
    {
        baseScaleX = Mathf.Abs(transform.localScale.x);
        hp = CONstitution * 10;
        if (hpBar != null)
        {
            hpBar.unit = this;
            hpBar.HpBarSetting();
        }
    }
    public void ConfigureBeltScroll(BeltScrollManager manager)
    {
        beltScroll = manager;
        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.gravityScale = 1f;
            body.constraints |= RigidbodyConstraints2D.FreezeRotation;
        }
    }
    public void MoveOnBeltTurn(Vector2 direction)
    {
        MoveOnBeltTurn(direction, beltMoveDistance);
    }
    public void MoveOnBeltTurn(Vector2 direction, float distance)
    {
        if (direction.sqrMagnitude <= 0f || distance <= 0f)
        {
            return;
        }

        Vector3 nextPosition = transform.position + (Vector3)(direction.normalized * distance);
        if (beltScroll != null)
        {
            nextPosition = beltScroll.ClampToLane(nextPosition);
        }

        transform.position = nextPosition;
        FaceDirection(direction.x);
    }
    public void FaceTarget(Unit targetUnit)
    {
        if (targetUnit == null)
        {
            return;
        }

        FaceDirection(targetUnit.transform.position.x - transform.position.x);
    }
    private void FaceDirection(float directionX)
    {
        if (Mathf.Abs(directionX) < 0.01f)
        {
            return;
        }

        Vector3 scale = transform.localScale;
        float facingSign = Mathf.Sign(directionX) * Mathf.Sign(team);
        scale.x = baseScaleX * facingSign;
        transform.localScale = scale;
    }
    public virtual void TurnStart()
    {
        quickMoveCount += DEXterity - 10; //임시로 그냥 10넘으면 10깍고 행동하게 해놈 나중에 버프 형태로 수정
    }
    public abstract void StairSelect();
    public virtual IEnumerator Walk()
    {
        if (nowStair == null)
        {
            StairSelect();
        }
        else
        {
            nowStair.ascend();
            yield return new WaitForSeconds(1f);
            if (quickMoveCount >= 10 || bonusActionCount > 0)
            {
                BattleManager.Instance.TimeAction(1);
                while (quickMoveCount >= 10 || bonusActionCount > 0)
                {
                    if (nowStair == null)
                    {
                        StairSelect();
                    }
                    if (quickMoveCount >= 10) quickMoveCount -= 10;
                    else if (bonusActionCount > 0) bonusActionCount -= 1;
                    if (nowStair == null) { StairSelect(); break; }
                    nowStair.ascend();
                    if (nowStair == null)
                    {
                        quickMoveCount += 10;
                        StairSelect();
                    }
                    yield return new WaitForSeconds(1f);
                }
                BattleManager.Instance.TimeAction(-1);
            }
        }
    }
    public virtual void StairEnd()
    {
        if (StairInfoButton != null)
        {
            StairInfoButton.gameObject.SetActive(false);
        }
        if (quickMoveCount >= 10 || bonusActionCount > 0) { StairSelect(); }
    }
    private void OnMouseDown()
    {
        if (StairHandManager.Instance.target == this)
        {
            StairHandManager.Instance.StairSellected();
            return;
        }
        StairHandManager.Instance.TargetSelect(this);
        if (GameManager.Instance.quickBattle)
        {
            StairHandManager.Instance.StairSellected();
        }
    }
    public void Hit(float damage, Unit attacker)
    {
        if (attacker == null) return;

        hp -= damage * attacker.STRength * 0.1f;
        if (hpBar != null)
        {
            hpBar.HpBarSetting();
        }
    }
}




