using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICameraMode
{
    Vector3 GetCameraPosition(CameraHandler cam);
}


