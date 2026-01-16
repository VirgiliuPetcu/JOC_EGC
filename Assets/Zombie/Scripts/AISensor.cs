using System.Collections.Generic;
using System.Linq.Expressions;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UIElements;

public class AISensor : MonoBehaviour
{
    public float distance;
    public float angle;
    public float height;
    public Color meshColor = Color.red;
    Mesh mesh;

    public LayerMask ObstacleMask;
    public int ScanFrequency = 30;
    public LayerMask TargetMask;
    Collider[] colliders = new Collider[50];
    int count;
    public  float scanIterval;
    public  float scanTimer;
    public LayerMask AllyMask;
    Animator animator;
    AiLocomotion aiLocomotion;


    public List<GameObject> objects  = new List<GameObject>();

    void Start()
    {
        scanIterval = 1.0f / ScanFrequency;
        aiLocomotion = GetComponent<AiLocomotion>();
        animator  = GetComponent<Animator>();
    }
    public bool isInSight(GameObject obj) {
        Vector3 origin = transform.position ;
        Vector3 dest = obj.transform.position + Vector3.up;
        Vector3 dest2 = obj.transform.position ;
        Vector3 direction = dest - origin;
        Vector3 direction2 = dest2 - origin;
        if ( !(direction.y < 0 || direction.y > height   || direction2.y < 0 ||  direction2.y > height)) {
           // Debug.Log("height fail");
            return false;
        }
        direction.y = 0;
        float deltaAngle = Vector3.Angle(direction, transform.forward);
        if (deltaAngle > angle) {
            return false;
        }

        origin.y += height / 2;
        dest.y = origin.y;
        if (Physics.Linecast(origin, dest, ObstacleMask)) {
            return false;
        }

        return true;
    }   

    // Update is called once per frame
    void Update()
    {
        scanTimer -= Time.deltaTime;
        if (scanTimer < 0) {

            scanTimer += scanIterval;
            Scan();
        }
    }



   
    private void Scan()
    {
        count = Physics.OverlapSphereNonAlloc(transform.position, distance, colliders, TargetMask,QueryTriggerInteraction.Collide);
        objects.Clear();
        for (int i = 0; i < count; i++) { 
            
            GameObject obj = colliders[i].gameObject;
            if (isInSight(obj)) { 
                objects.Add(obj);
                if (aiLocomotion.ChaseMode == false) { 
                    aiLocomotion.ChaseMode = true;
                    aiLocomotion.WanderMode = false;
                    
                }
               


            }
            if (aiLocomotion.ChaseMode)
            {
                AlertNeighbors();
            }

        }
    }


    void AlertNeighbors()
    {
        // Reuse the 'colliders' array to save memory, but this time scan using AllyMask
        int allyCount = Physics.OverlapSphereNonAlloc(transform.position, distance, colliders, AllyMask);

        for (int i = 0; i < allyCount; i++)
        {
            // Try to find the AI script on the object we found
            AiLocomotion neighbor = colliders[i].GetComponentInParent<AiLocomotion>();

            // If it is a zombie, and it's not ME
            if (neighbor != null && neighbor != aiLocomotion)
            {
                // Force them into Chase Mode
                neighbor.ChaseMode = true;
                neighbor.WanderMode = false;
            }
        }
    }
    Mesh CreateWedgeMehs() { 

        Mesh tempMesh = new Mesh();

        int segments = 10;
      
        int numTriangles = (segments * 4) +2 +2 ;
        int numVertices = numTriangles * 3;
        Vector3[] vertices = new Vector3[numVertices];
        int[] triangles = new int[numVertices];

        Vector3 bottomCenter = Vector3.zero;
        Vector3 bottomLeft = Quaternion.Euler(0, -angle , 0) * Vector3.forward * distance;
        Vector3 bottomRight = Quaternion.Euler(0, angle , 0) * Vector3.forward * distance;
        Vector3 topCenter = bottomCenter + Vector3.up * height;
        Vector3 topLeft = bottomLeft + Vector3.up * height;
        Vector3 topRight = bottomRight + Vector3.up * height;


        int vert = 0;
        vertices[vert++] = bottomCenter;
        vertices[vert++] = bottomLeft;
        vertices[vert++] = topLeft;

        vertices[vert++] = topLeft;
        vertices[vert++] = topCenter;
        vertices[vert++] = bottomCenter;

        vertices[vert++] = bottomCenter;
        vertices[vert++] = topCenter;
        vertices[vert++] = topRight;

        vertices[vert++] = topRight;
        vertices[vert++] = bottomRight;
        vertices[vert++] = bottomCenter;

        float currentAngle = -angle;
        float deltaAngle = angle * 2 / segments;
        for (int i = 0; i < segments;  i++)
        {
          
            bottomLeft = Quaternion.Euler(0, currentAngle, 0) * Vector3.forward * distance;
             bottomRight = Quaternion.Euler(0, currentAngle + deltaAngle, 0) * Vector3.forward * distance;
         
             topLeft = bottomLeft + Vector3.up * height;
            topRight = bottomRight + Vector3.up * height;
            vertices[vert++] = bottomLeft;
            vertices[vert++] = bottomRight;
            vertices[vert++] = topRight;

            vertices[vert++] = topRight;
            vertices[vert++] = topLeft;
            vertices[vert++] = bottomLeft;

            vertices[vert++] = topCenter;
            vertices[vert++] = topLeft;
            vertices[vert++] = topRight;

            vertices[vert++] = bottomCenter;
            vertices[vert++] = bottomRight;
            vertices[vert++] = bottomLeft;
            currentAngle += deltaAngle;
        }

      
        for (int i = 0; i < numVertices; ++i)
        {
            triangles[i] = i;
        }
        tempMesh.vertices = vertices;
        tempMesh.triangles = triangles;
        tempMesh.RecalculateNormals();
            return tempMesh;
    }
    private void OnValidate() {
        mesh = CreateWedgeMehs();
    
    }
    private void OnDrawGizmos()
    {
        if (mesh == null) {
            mesh = CreateWedgeMehs();
        }
        Gizmos.color = meshColor;
        Gizmos.DrawMesh(mesh, transform.position, transform.rotation);
        Gizmos.DrawWireSphere(transform.position, distance);
        for (int i = 0; i < count; i++)
        {
            Gizmos.DrawSphere(colliders[i].transform.position, 0.2f);
        }
        Gizmos.color = Color.green;
        foreach (var obj in objects) {
            Gizmos.DrawSphere(obj.transform.position + Vector3.up , 0.2f);
        }
    }
}


