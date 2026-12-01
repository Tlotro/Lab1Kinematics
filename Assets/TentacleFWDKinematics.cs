using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TentacleFWDKinematics : MonoBehaviour
{
    public int jointCount = 8;
    public float maxAnglePerJoint = 35f;
    public float turnSpeed = 60f;          
    public Transform target;               

    public Transform[] joints;            
    public float[] jointAngles;
    public float[] targetAngles;
    private Vector3[] rotationAxis;

    public Vector3 TipPosition;

    public void Initialize(int joints)
    {
        jointCount = joints;
        BuildChain();

        RandomizeTarget();
    }

    private void BuildChain()
    {
        Clear();

        joints = new Transform[jointCount];
        jointAngles = new float[jointCount];
        targetAngles = new float[jointCount];
        rotationAxis = new Vector3[jointCount];

        Transform parent = transform;
        for (int i = 0; i < jointCount; i++)
        {
            GameObject j = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            j.name = $"Joint_{i}";
            j.transform.SetParent(parent, false);
            
            j.transform.localPosition = (i == 0) ? Vector3.zero : new Vector3(0, 1, 0);
            j.transform.localRotation = Quaternion.identity;
            rotationAxis[i] = Random.onUnitSphere;
            joints[i] = j.transform;
            parent = j.transform;

            GameObject l = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            l.name = $"Limb_{i}";
            l.transform.SetParent(parent, false);

            l.transform.localPosition = new Vector3(0, 1, 0);
            l.transform.localRotation = Quaternion.identity;
            parent = l.transform;
        }
    }

    private void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    public void RandomizeTarget()
    {
        for (int i = 0; i < jointCount; i++)
        {
            targetAngles[i] = Random.Range(-maxAnglePerJoint, maxAnglePerJoint);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (joints == null || joints.Length == 0 || target == null) return;

        bool done = true;

        for (int i = 0; i < jointCount; i++)
        {
            jointAngles[i] = Mathf.MoveTowards(
                jointAngles[i],
                targetAngles[i],
                turnSpeed * Time.deltaTime);

            if (done && jointAngles[i] != targetAngles[i])
                done = false;

            joints[i].localRotation = Quaternion.AngleAxis(jointAngles[i], rotationAxis[i]);
        }

        Vector3 TipPosition = transform.position;
        Quaternion TipRotation = transform.rotation;

        for (int i = 0; i < jointCount; i++)
        {
            TipRotation *= joints[i].localRotation;
            TipPosition += TipRotation * Vector3.up * 2;
        }

        target.position = TipPosition;

        if (done)
            RandomizeTarget();
    }
}
