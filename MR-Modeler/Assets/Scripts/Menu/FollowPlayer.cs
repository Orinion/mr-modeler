using System;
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

    Vector3 forward => new Vector3 (player.forward.x, 0.0f, player.forward.z);
    Vector3 goal => Player + forward * OptimalDistanceToPlayer;
    Vector3 Player => new Vector3(player.position.x, transform.position.y, player.position.z);
    Vector3 PlayerDistance => transform.position - Player;
    Vector3 lookPosition => transform.position + (forward.normalized + PlayerDistance.normalized).normalized;

    // Update is called once per frame
    void FixedUpdate()
    {
        // Optimal point = infront of player
        var difference = transform.position - goal;
        if (difference.sqrMagnitude > MaxDistanceToOptimalPosition)
        {
            transform.position -= difference * Time.fixedDeltaTime * Speed;
            transform.LookAt(lookPosition);
        }
        // Push away if to close to player
        difference = PlayerDistance;
        if (difference.sqrMagnitude < MinDistancePlayer)
        {
            transform.position += difference.normalized * 0.1f * Time.fixedDeltaTime * Speed;
            transform.LookAt(lookPosition);
        }

    }

    private void Start()
    {
        OVRManager.HMDMounted += OnHMDMounted;
    }

    private void OnHMDMounted()
    {
        transform.position = goal;
        transform.LookAt(lookPosition);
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
            var diff = newDistance - distance;
            if((transform.position + diff - player.position).sqrMagnitude > MinDistancePlayer
                && (transform.position + diff - goal).sqrMagnitude < MaxDistanceToOptimalPosition)
                transform.position += diff;
            // orient for player
            transform.LookAt(lookPosition);
        }
    }
}
