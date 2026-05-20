using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    [Header("Float Settings")]
    public float floatAmplitude = 20f;    
    public float floatSpeed = 1.5f;     

    [Header("Fade/Pulse Settings")]
    public bool enablePulse = true;
    public float pulseMinAlpha = 0.4f;    
    public float pulseMaxAlpha = 1.0f;    
    public float pulseSpeed = 1.2f;      

    private TextMeshProUGUI tmpText;    

    private Vector3 startPosition;
    private float timeOffset;

    void Start()
    {
        tmpText = GetComponent<TextMeshProUGUI>();

        startPosition = transform.localPosition;
        timeOffset = Random.Range(0f, Mathf.PI * 2);
    }

    void Update()
    {
        float newY = startPosition.y + Mathf.Sin((Time.time + timeOffset) * floatSpeed) * floatAmplitude;
        transform.localPosition = new Vector3(startPosition.x, newY, startPosition.z);

        if (enablePulse && tmpText != null)
        {
            float alpha = Mathf.Lerp(pulseMinAlpha, pulseMaxAlpha,
                          (Mathf.Sin((Time.time + timeOffset) * pulseSpeed) + 1f) / 2f);

            Color c = tmpText.color;
            c.a = alpha;
            tmpText.color = c;
        }
    }
}