using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    [SerializeField]
    Transform player;

    [SerializeField]
    float MinDistancePlayer = 0.1f;
    [SerializeField]
    float OptimalDistanceToPlayer = 0.2f;
    [SerializeField]
    float MaxDistanceToOptimalPosition = 0.2f;
    [SerializeField]
    float Speed = 2f;

    Vector3 goal => player.position + player.transform.forward * OptimalDistanceToPlayer;

    // Update is called once per frame
    void FixedUpdate()
    {
        // Optimal point = infront of player
        var distance = transform.position - goal;
        distance.y = 0;
        if (distance.sqrMagnitude > MaxDistanceToOptimalPosition)
        {
            transform.position -= distance * Time.deltaTime * Speed;
        }
        // Push away if to close to player
        distance = transform.position - player.position;
        distance.y = 0;
        if (distance.sqrMagnitude < MinDistancePlayer)
        {
            transform.position += distance * Time.deltaTime * Speed;
        }
        // orient like player
        var dir = player.transform.rotation * Vector3.forward;
        dir.y = 0;
        transform.LookAt(transform.position + dir);

    }

    void Update()
    {
        // Rotate according to thumbstick
        float f = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick).x;
        if (f != 0f)
        {
            var distance = transform.position - player.position;
            distance.y = 0;            
            transform.position += Quaternion.AngleAxis(f, Vector3.up) * distance - distance;

            var dir = player.transform.rotation * Vector3.forward;
            dir.y = 0;
            transform.LookAt(transform.position + dir);
        }
    }
}
