using UnityEngine;

public class test : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int start = 7;
        int end = 3;

        for (int i = start; ; i = (i + 1) % 10)
        {
            Debug.Log(i);

            if (i == end)
                break;
        }
    }


}
