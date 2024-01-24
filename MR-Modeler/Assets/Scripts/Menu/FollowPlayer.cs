using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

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
    Vector3 PlayerDistance => new Vector3(transform.position.x - player.position.x, 0, transform.position.z - player.position.z);

    // Update is called once per frame
    void FixedUpdate()
    {
        // Optimal point = infront of player
        var distance = transform.position - goal;
        distance.y = 0;
        if (distance.sqrMagnitude > MaxDistanceToOptimalPosition)
        {
            transform.position -= distance * Time.fixedDeltaTime * Speed;
        }
        // Push away if to close to player
        distance = PlayerDistance;
        if (distance.sqrMagnitude < MinDistancePlayer)
        {
            transform.position += distance * Time.fixedDeltaTime * Speed;
        }
        // orient for player
        transform.LookAt(transform.position + PlayerDistance);

    }

    void Update()
    {
        // Rotate according to thumbstick
        Vector2 input = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick);
        if (input.x != 0f)
        {
            var distance = PlayerDistance;
            transform.position += Quaternion.AngleAxis(input.x, Vector3.up) * distance - distance;
        }
        if (input.y != 0f)
        {
            var distance = PlayerDistance;
            var newDistance = (1 + input.y / 100) * distance;
            transform.position += newDistance - distance;
        }
    }
}
