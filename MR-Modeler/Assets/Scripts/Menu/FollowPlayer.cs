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

    float hight = 0.2f;

    Vector3 forward => new Vector3 (player.forward.x, 0.0f, player.forward.z);
    Vector3 goal => Player + forward * OptimalDistanceToPlayer;
    HandPosition hand => HandPosition.Instance;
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
        float playerHight = Mathf.Min(hand.lPos.y, hand.rPos.y, player.transform.position.y);
        if (transform.position.y + hight < playerHight)
        {
            Vector3 hightGoal = new(transform.position.x, playerHight, transform.position.z);
            transform.position = hightGoal;
        }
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

        // Slerp hight
        float playerHight = Mathf.Min(hand.lPos.y, hand.rPos.y, player.transform.position.y);
        float maxPlayerHight = Mathf.Max(hand.lPos.y, hand.rPos.y, player.transform.position.y);
        if (transform.position.y + hight < playerHight || transform.position.y + hight > maxPlayerHight)
        {
            Vector3 hightGoal = new(transform.position.x, playerHight, transform.position.z);
            transform.position = Vector3.Slerp(transform.position, hightGoal, 0.2f * Time.deltaTime);
        }
    }
}
