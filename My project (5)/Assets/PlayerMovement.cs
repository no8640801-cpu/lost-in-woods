using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float baseSpeed = 6f;
    public float mudSpeedMultiplier = 0.7f;

    
    public float mudFriction = 1.8f;

    private bool isInMud = false;
    private Vector3 velocity;

    public void EnterMud(float multiplier, float inertia)
    {
        isInMud = true;
        mudSpeedMultiplier = multiplier;
      
        mudFriction = Mathf.Lerp(5f, 1.2f, Mathf.Clamp01(inertia));
    }

    public void ExitMud()
    {
        isInMud = false;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 inputDir = new Vector3(h, 0f, v);
        if (inputDir.sqrMagnitude > 1f)
            inputDir.Normalize();

        if (isInMud)
        {
            
            Vector3 push = inputDir * (baseSpeed * mudSpeedMultiplier) * (mudFriction * Time.deltaTime);
            velocity += push;

            
            velocity = Vector3.Lerp(velocity, Vector3.zero, mudFriction * Time.deltaTime);
        }
        else
        {
           
            velocity = inputDir * baseSpeed;
        }

        transform.position += velocity * Time.deltaTime;
    }
}