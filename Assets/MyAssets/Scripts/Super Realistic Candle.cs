using UnityEngine;

public class SuperRealisticCandle : MonoBehaviour
{
    Light getLight => GetComponent<Light>();
    float originalintensity = 1f;
    float counter = 0f;
[SerializeField] float updateRate = 0.1f;
    void Start()
    {
        // if (GetComponent<Light>() != null) getLight = GetComponent<Light>();
        //getLight = GetComponent<Light>();
        originalintensity = getLight.intensity;
    }

    
    void Update()
    {

        counter += Time.deltaTime;
        // ' counter = counter + Time.deltaTime;' longer version of the line above
        if (counter >= updateRate)
        {
            getLight.intensity = Random.Range(0.025f, originalintensity);
            counter = 0f;
        }
    }
}
