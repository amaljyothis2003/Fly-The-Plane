using UnityEngine;

public class Tyre : MonoBehaviour
{
    
    [SerializeField] private float tyreturnSpeed = 120f;
    [SerializeField] private Transform[] tyres;
   float input;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        input = Input.GetAxisRaw("Horizontal");
        float tyreRotation = Mathf.LerpAngle(0, input * 30f, Time.deltaTime * tyreturnSpeed);
        for (int i = 0; i < tyres.Length; i++)
        {
            tyres[i].localRotation = Quaternion.Euler(0, tyreRotation, 0);
        }
    }
}