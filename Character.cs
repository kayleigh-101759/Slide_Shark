using UnityEngine;

public enum SIDE { Left, Mid, Right }

public class Character : MonoBehaviour
{
    public SIDE m_Side = SIDE.Mid;
    public float XValue = 2f;
    
    public float laneChangeSpeed = 5f;   // Smootness

    private float targetX;
    private CharacterController m_char;

    void Start()
    {
        m_char = GetComponent<CharacterController>();
        targetX = 0f;
    }

    void Update()
    {
        bool swipeLeft = Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow);
        bool swipeRight = Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow);

        if (swipeLeft)
        {
            if (m_Side == SIDE.Mid)
            {
                m_Side = SIDE.Left;
                targetX = -XValue;
            }
            else if (m_Side == SIDE.Right)
            {
                m_Side = SIDE.Mid;
                targetX = 0;
            }
        }

        if (swipeRight)
        {
            if (m_Side == SIDE.Mid)
            {
                m_Side = SIDE.Right;
                targetX = XValue;
            }
            else if (m_Side == SIDE.Left)
            {
                m_Side = SIDE.Mid;
                targetX = 0;
            }
        }

        // Smooth movement (lerp)
        Vector3 pos = transform.position;
        pos.x = Mathf.Lerp(pos.x, targetX, Time.deltaTime * laneChangeSpeed);
        transform.position = pos;
    }
}