using System.Collections.Generic;
using UnityEngine;

public class BeltScrollManager : MonoBehaviour
{
    public static BeltScrollManager Instance { get; private set; }

    [Header("Stage")]
    public float playerStartX = -4.5f;
    public float enemyStartX = 2.5f;
    public float groundY = -2.35f;
    public float cameraLead = 2.5f;
    public float cameraMinX = 0f;
    public float cameraSmooth = 8f;

    [Header("Turn Rules")]
    public float engagementDistance = 1.8f;

    private Camera mainCamera;
    private Transform playerFollowTarget;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LateUpdate()
    {
        FollowPlayer();
    }

    public static BeltScrollManager Ensure()
    {
        if (Instance != null)
        {
            return Instance;
        }

        GameObject managerObject = new GameObject("BeltScrollManager");
        return managerObject.AddComponent<BeltScrollManager>();
    }

    public void RegisterUnit(Unit unit)
    {
        if (unit == null)
        {
            return;
        }

        unit.ConfigureBeltScroll(this);
        if (unit.team == 1 && playerFollowTarget == null)
        {
            playerFollowTarget = unit.transform;
        }
    }

    public void PlaceInitialUnits(List<Unit> players, List<Unit> allUnits)
    {
        int playerIndex = 0;
        int enemyIndex = 0;

        foreach (Unit unit in allUnits)
        {
            if (unit == null)
            {
                continue;
            }

            if (unit.team == 1)
            {
                unit.transform.position = new Vector3(playerStartX, groundY, 0f);
                playerIndex++;
            }
            else
            {
                unit.transform.position = new Vector3(enemyStartX + enemyIndex * 2f, groundY, 0f);
                enemyIndex++;
            }

            RegisterUnit(unit);
        }

        if (players.Count > 0 && players[0] != null)
        {
            playerFollowTarget = players[0].transform;
            foreach (Unit unit in allUnits)
            {
                if (unit != null && unit.team != 1)
                {
                    unit.FaceTarget(players[0]);
                    players[0].FaceTarget(unit);
                }
            }
        }
    }

    public Unit FindNearestOpponent(Unit seeker)
    {
        if (seeker == null || BattleManager.Instance == null)
        {
            return null;
        }

        Unit nearest = null;
        float nearestDistance = float.MaxValue;
        foreach (Unit unit in BattleManager.Instance.UnitList)
        {
            if (unit == null || unit == seeker || unit.team == seeker.team || unit.hp <= 0f)
            {
                continue;
            }

            float distance = Vector2.Distance(seeker.transform.position, unit.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = unit;
            }
        }

        return nearest;
    }

    public bool IsInEngagementRange(Unit unit, Unit target)
    {
        if (unit == null || target == null)
        {
            return false;
        }

        return Vector2.Distance(unit.transform.position, target.transform.position) <= engagementDistance;
    }

    public Vector3 ClampToLane(Vector3 position)
    {
        return position;
    }

    private void FollowPlayer()
    {
        if (playerFollowTarget == null)
        {
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
        {
            return;
        }

        Vector3 cameraPosition = mainCamera.transform.position;
        float targetX = Mathf.Max(cameraMinX, playerFollowTarget.position.x + cameraLead);
        cameraPosition.x = Mathf.Lerp(cameraPosition.x, targetX, Time.deltaTime * cameraSmooth);
        mainCamera.transform.position = cameraPosition;
    }
}



