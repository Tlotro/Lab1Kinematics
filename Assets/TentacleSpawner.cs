using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TentacleSpawner : MonoBehaviour
{
    public int sideCount = 4;
    public float spacing = 5f;

    public int jointsPerTentacle = 8;
    public float segmentLength = 0.5f;
    public float jointRadius = 0.08f;
    public float maxAnglePerJoint = 35f;
    public float turnSpeed = 60f;
    public bool FWD = true;

    public void Start()
    {
        Clear();

        List<Vector2> positions = BuildSquarePositions(sideCount, spacing);

        foreach (var p in positions)
        {
            if (FWD)
            CreateTentacleFWDKinematicAt(new Vector3(p.x, 0, p.y));
            else
            CreateTentacleBWDKinematicAt(new Vector3(p.x, 0, p.y));
        }
    }

    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    /// <summary>
    /// Because it's used in both
    /// </summary>
    /// <param name="perSide"></param>
    /// <param name="step"></param>
    /// <returns></returns>
    private List<Vector2> BuildSquarePositions(int perSide, float step)
    {
        var list = new List<Vector2>();

        float half = (perSide - 1) * step * 0.5f;

        for (int i = 0; i < perSide; i++)
        {
            for (int j = 0; j < perSide; j++)
            {
                list.Add(new Vector2(-half + i * step, -half + j * step));
            }
        }


        return list;
    }
    
    private void CreateTentacleFWDKinematicAt(Vector3 worldPos)
    {
        GameObject root = new GameObject("Tentacle");
        root.transform.SetParent(transform, false);
        root.transform.position = worldPos;

        root.transform.rotation = Quaternion.identity;

        TentacleFWDKinematics t = root.AddComponent<TentacleFWDKinematics>();
        t.maxAnglePerJoint = maxAnglePerJoint;
        t.turnSpeed = turnSpeed;
        t.Initialize(jointsPerTentacle);

        GameObject targetGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        targetGO.transform.localScale = Vector3.one*3;
        targetGO.transform.SetParent(transform, true);

        t.target = targetGO.transform;
    }

    private void CreateTentacleBWDKinematicAt(Vector3 worldPos)
    {
        GameObject root = new GameObject("Tentacle");
        root.transform.SetParent(transform, false);
        root.transform.position = worldPos;

        root.transform.rotation = Quaternion.identity;

        TentacleBWDKinematics t = root.AddComponent<TentacleBWDKinematics>();
        t.maxAnglePerJoint = maxAnglePerJoint;
        t.turnSpeed = turnSpeed;

        GameObject targetGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        targetGO.transform.localScale = Vector3.one * 3;
        targetGO.transform.SetParent(transform, true);

        t.target = targetGO.transform;
        t.Initialize(jointsPerTentacle);
    }
}
