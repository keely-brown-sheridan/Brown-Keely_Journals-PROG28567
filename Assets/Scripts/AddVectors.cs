using UnityEngine;



public class AddVectors : MonoBehaviour
{
    public Transform rTransform;
    public Transform bTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector2 rPos = rTransform.position;
        Vector2 d = new Vector2(0, 1);

        Vector2 addedVectors2 = new Vector2(rPos.x + d.x, rPos.y + d.y);
        Vector2 addedVectors = rPos + d;

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 rPos = rTransform.position;
        Vector2 origin = new Vector2(0, 0);

        if(Input.GetKey(KeyCode.R))
        {
            Debug.DrawLine(origin, rPos, Color.red);
        }

        Vector2 bPos = bTransform.position;
        if(Input.GetKey(KeyCode.B))
        {
            Debug.DrawLine(origin, bPos, Color.blue);
        }


        //Vector2 rPlusB = rPos + bPos;
        //if (Input.GetKey(KeyCode.R) && Input.GetKey(KeyCode.B))
        //{
        //    Debug.DrawLine(origin, rPlusB, Color.magenta);
        //}

        //R to B?
        //Or B to R?

        //R - B


        //WE ARE MOVING TOWARDS R, not B
        Vector2 rMinusB = rPos - bPos;
        if (Input.GetKey(KeyCode.R) && Input.GetKey(KeyCode.B))
        {
            Debug.DrawLine(origin, rMinusB, Color.magenta);
        }




        //if (Input.GetKeyDown(KeyCode.M))
        //{
        //    //Calculate the magnitude of rPlusB

        //    float xValue = rPlusB.x;
        //    float yValue = rPlusB.y;
        //    float magnitude = Mathf.Sqrt(xValue * xValue + yValue * yValue);

        //    Debug.Log(magnitude);
        //}




    }
}
