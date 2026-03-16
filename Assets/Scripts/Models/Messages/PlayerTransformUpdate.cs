using System.Collections.Generic;
using UnityEngine;

public class PlayerTransformUpdate
{
    public Vector3 Position {get; private set;}
    public Vector3 Rotation {get; private set;}

    public PlayerTransformUpdate(Dictionary<string, object> data)
    {
        float posX = float.Parse(data["positionX"].ToString());
        float posY = float.Parse(data["positionY"].ToString());
        float posZ = float.Parse(data["positionZ"].ToString());

        Position = new Vector3(posX, posY, posZ);

        float rotX = float.Parse(data["rotationX"].ToString());
        float rotY = float.Parse(data["rotationY"].ToString());
        float rotZ = float.Parse(data["rotationZ"].ToString());

        Rotation = new Vector3(rotX, rotY, rotZ);
    }
}
