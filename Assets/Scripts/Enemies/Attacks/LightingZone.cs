
using UnityEngine;

public class LightingZone : MonoBehaviour
{
    [Header("Lighting Stats")]
    [SerializeField] GameObject Lighting;
    [SerializeField] Material currentColor;
    [SerializeField] Material endColor;
    [SerializeField] float Transparency = .5f;
    [SerializeField] float spawnLightingCountDown = 2f;
    [SerializeField] float attackRate = 2f;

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
        spawnLightingCountDown -= Time.deltaTime;

        ChangeColorOverTime();
        SpawnLightingAttack();
    }

    void SpawnLightingAttack()
    {
        Vector3 lightZone = transform.position;

        if (spawnLightingCountDown <= 0)
        {
            Instantiate(Lighting, new Vector3(lightZone.x, lightZone.y + 3, lightZone.z), Quaternion.identity);
            //lightingClone.GetComponent<LightingAttack>().DestoryLightingAttack();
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

    public float GetAttackRate() => attackRate;
}
