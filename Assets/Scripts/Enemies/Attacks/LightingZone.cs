
using UnityEngine;

public class LightingZone : MonoBehaviour
{
    [Header("Lighting Stats")]
    [SerializeField] GameObject Lighting;
    [SerializeField] Material currentColor;
    [SerializeField] Material endColor;
    [SerializeField] float Transparency = .5f;
    [SerializeField] float attckCountDown = 2f;

    float x = 0, y = 0, z = 0;

    Color timerColor;
    Color settingColor;

    void Start()
    {
        timerColor = transform.GetComponent<MeshRenderer>().material.color;
        timerColor.a = Transparency;

        transform.GetComponent<MeshRenderer>().material.color = timerColor;

        currentColor.color = Color.red;
    }

    // Update is called once per frame
    void Update()
    {
        attckCountDown -= Time.deltaTime;

        ChangeColorOverTime();
        SpawnLightingAttack();
    }

    void SpawnLightingAttack()
    {
        if (attckCountDown <= 0)
        {

            Instantiate(Lighting, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    void ChangeColorOverTime()
    {
        //r color
        settingColor.r = Mathf.MoveTowards(currentColor.color.r, endColor.color.r, Time.deltaTime);

        //g color
        settingColor.g = Mathf.MoveTowards(currentColor.color.g, endColor.color.g, Time.deltaTime);

        //b color
        settingColor.b = Mathf.MoveTowards(currentColor.color.b, endColor.color.b, Time.deltaTime);

        //a color
        settingColor.a = Mathf.MoveTowards(currentColor.color.a, endColor.color.a, Time.deltaTime);

        currentColor.color = settingColor;
        transform.GetComponent<MeshRenderer>().material = currentColor;
    }
}
