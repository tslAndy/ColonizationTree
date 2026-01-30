using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Generator : MonoBehaviour
{
    public int POINTS_COUNT = 1000;
    public float MAX_RAND_DELTA = 0.01f;
    public float STEP = 1f;
    public float SCAN_RADIUS = 5f;
    public float DELETE_RADIUS = 4f;
    public int STEPS_COUNT = 100;
    public float RAD_STEP_SCALE;

    private const float SIZE = 100f;
    private const float SPAWN_X = 50f;
    private const float SPAWN_Y = 60f;
    private const float SPAWN_Z = 50f;
    private const float SPAWN_RAD = 40f;

    private Vector3 center = new(SPAWN_X, SPAWN_Y, SPAWN_Z);

    [HideInInspector]
    public List<Branch> branches;
    private List<Vector3> points;

    private void Awake()
    {
        branches = new List<Branch>(200);
        points = new List<Vector3>(POINTS_COUNT);

        for (int i = 0; i < POINTS_COUNT; i++)
        {
            Vector3 dir = Random.onUnitSphere * (0.3f + Random.value * 0.7f) * SPAWN_RAD;
            Vector3 pos = center + dir;
            points.Add(pos);
        }

        branches.Clear();
        Branch first = new Branch
        {
            pos = new Vector3(SIZE * 0.5f, 0, SIZE * 0.5f),
            active = true,
            dir = Vector3.up,
            parent_id = -1,
            rad = 1f,
        };
        branches.Add(first);

        for (int i = 0; i < STEPS_COUNT; i++)
        {
            InfluenceBranches();
            Step();
        }
    }

    private void InfluenceBranches()
    {
        for (int i = 0; i < points.Count; i++)
        {
            Vector3 point = points[i];

            int best_index = -1;
            float best_dist = float.MaxValue;

            for (int j = 0; j < branches.Count; j++)
            {
                Branch branch = branches[j];
                float dist = (point - branch.pos).sqrMagnitude;
                if (dist > best_dist || dist > SCAN_RADIUS * SCAN_RADIUS)
                    continue;

                best_dist = dist;
                best_index = j;
            }

            if (best_index == -1)
                continue;

            best_dist = MathF.Sqrt(best_dist);
            if (best_dist < DELETE_RADIUS)
                points.RemoveAt(i);

            Branch best_branch = branches[best_index];
            Vector3 delta = (point - best_branch.pos) / best_dist;

            if (!best_branch.active)
                best_branch.dir = delta;
            best_branch.active = true;
            best_branch.dir += delta;
            branches[best_index] = best_branch;
        }
    }

    private void Step()
    {
        int step_len = branches.Count;
        for (int i = 0; i < step_len; i++)
        {
            Branch branch = branches[i];
            if (!branch.active)
                continue;

            branch.dir = Vector3.Normalize(branch.dir);

            Branch new_branch = default;
            new_branch.pos = branch.pos + branch.dir * STEP;
            new_branch.dir = Vector3.Normalize(branch.dir + Random.onUnitSphere * MAX_RAND_DELTA);
            new_branch.active = true;
            new_branch.parent_id = i;
            new_branch.rad = branch.rad * RAD_STEP_SCALE;

            branch.active = false;
            branches[i] = branch;

            if (new_branch.rad < 0.1f)
                continue;

            if (
                Vector3.Distance(branch.pos, center) < SPAWN_RAD
                && Vector3.Distance(new_branch.pos, center) > SPAWN_RAD
            )
                continue;

            if (
                new_branch.pos.x < 0f
                || new_branch.pos.y > SIZE
                || new_branch.pos.y < 0f
                || new_branch.pos.y > SIZE
                || new_branch.pos.z < 0f
                || new_branch.pos.z > SIZE
            )
                continue;

            branches.Add(new_branch);
        }
    }
}

public struct Branch
{
    public Vector3 pos,
        dir;
    public int parent_id;
    public float rad;
    public bool active;
}
