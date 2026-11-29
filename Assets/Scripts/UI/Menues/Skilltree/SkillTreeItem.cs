using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class SkillTreeItem : MonoBehaviour
{
    
    public Skill skill;
    public Vector3 newPosition;

    private float isMoving = 0f; 
    private float Steps = 50f;

    private float StepX = 0f;
    private float StepY = 0f;

    void Update()
    {
        if (isMoving > 0f)
        {   
            if (isMoving < 2f)
            {
                transform.position = newPosition;
                isMoving = 0f;
                return;
            }
            float newX = transform.position.x - StepX;
            float newY = transform.position.y - StepY;

            transform.position = new Vector3 ( newX, newY, 0);

            isMoving -= 1f;
        }
    }

    public void startMoving()
    {
        isMoving = Steps;

        StepX = (transform.position.x - newPosition.x) / Steps;
        StepY = (transform.position.y - newPosition.y) / Steps; 
    }
    
}
