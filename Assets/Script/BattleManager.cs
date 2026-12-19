using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }
    public List<Unit> UnitList;
    public List<Unit> PlayerUnitList;
    public Unit target;
    public int actionTime = 0;
    public BeltScrollManager beltScroll;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            UnitList ??= new List<Unit>();
            PlayerUnitList ??= new List<Unit>();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void TurnSet(Unit unit)
    {
        if (unit == null) return;
        unit.TurnStart();
    }
    public void NextTurn()
    {
        UnitList.RemoveAll(unit => unit == null);
        PlayerUnitList.RemoveAll(unit => unit == null);

        foreach (Unit unit in UnitList.ToArray())
        {
            TurnSet(unit);
        }
    }
    public void TimeStop()
    {
        Time.timeScale = 0f;
    }
    public void TimeFlow()
    {
        Time.timeScale = 1;
    }
    public void BattleStart()
    {
        beltScroll = BeltScrollManager.Ensure();
        UnitSummon("TempPlayer");
        UnitSummon("Test2Lidium_0");
        beltScroll.PlaceInitialUnits(PlayerUnitList, UnitList);
        StartCoroutine(WalkStart());
    }
    public void TimeAction(int active)
    {
        if (active > 0)
        {
            if (Time.timeScale == 0) return;
            actionTime += active;
            Time.timeScale = 2;
        }
        else if (active < 0)
        {
            actionTime += active;
            Time.timeScale = 1;
        }
    }
    IEnumerator WalkStart()
    {
        yield return new WaitForSeconds(1f);
        while (true)
        {
            yield return new WaitForSeconds(1f);
            if (actionTime <= 0) { NextTurn(); Debug.Log($"TimeFlow{actionTime}"); }
            else { TimeAction(0); }
        }
    }
    public Unit UnitSummon(string UnitName)
    {
        GameObject unitObject = Resources.Load<GameObject>($"Prefab/Unit/{UnitName}");
        if (unitObject == null)
        {
            Debug.LogError($"Unit prefab not found: Prefab/Unit/{UnitName}");
            return null;
        }

        GameObject spawnedUnit = Instantiate(unitObject);
        Unit unit = spawnedUnit.GetComponent<Unit>();
        if (unit == null)
        {
            Debug.LogError($"Unit component not found on prefab: {UnitName}");
            Destroy(spawnedUnit);
            return null;
        }

        UnitList.Add(unit);
        if (unit.team == 1)
        {
            PlayerUnitList.Add(unit);
        }
        beltScroll?.RegisterUnit(unit);
        return unit;
    }
}
