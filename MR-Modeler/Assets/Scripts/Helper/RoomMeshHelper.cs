using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomMeshHelper : MonoBehaviour
{
    
    public MeshFilter meshFilter;
    public MeshRenderer meshRenderer, wireframeRenderer;

    public static RoomMeshHelper Instance;
    RoomMeshHelper() { Instance = this; }

}
