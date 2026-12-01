using UnityEngine;

public class TentacleBWDKinematics : MonoBehaviour
{
    public int jointCount = 8;
    public float maxAnglePerJoint = 35f;
    public float turnSpeed = 60f;
    public Transform tip;
    public Transform target;

    public Transform[] joints;
    public float[] jointAngles;
    public float[] targetAngles;
    private Vector3[] rotationAxis;

    public Vector3 TipPosition;

    public float tolerance = 0.1f;
    public float learningRate = 10f;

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
        GameObject tipGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        tipGO.name = $"Tip";
        tipGO.transform.SetParent(parent, false);
        tipGO.transform.localPosition = new Vector3(0, 1, 0);
        tipGO.transform.localRotation = Quaternion.identity;
        tip = tipGO.transform;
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
        target.position = transform.position + Random.insideUnitSphere * jointCount / 2;
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (joints == null || joints.Length == 0 || tip == null || target == null) return;

        Vector3 error = target.position - tip.position;
        if (error.magnitude < tolerance)
        { 
            RandomizeTarget(); 
        }

        Vector3[] jacobian = new Vector3[joints.Length];

        for (int i = 0; i < joints.Length; i++)
        {
            Vector3 r = tip.position - joints[i].position;
            jacobian[i] = Vector3.Cross(rotationAxis[i], r);
        }

        float[] deltaTheta = new float[joints.Length];
        for (int i = 0; i < joints.Length; i++)
        {
            deltaTheta[i] = Vector3.Dot(jacobian[i], error);
        }

        for (int i = 0; i < joints.Length; i++)
        {
            float angleChange = Mathf.Clamp(deltaTheta[i] * learningRate,-turnSpeed,turnSpeed) * Time.deltaTime;
            targetAngles[i] = Mathf.Clamp(targetAngles[i]+angleChange, -maxAnglePerJoint, maxAnglePerJoint);
            //targetAngles[i] = targetAngles[i] + angleChange;
            joints[i].rotation = Quaternion.AngleAxis(targetAngles[i], rotationAxis[i]);
        }
    }
}
