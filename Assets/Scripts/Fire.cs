using UnityEngine;
using TMPro;

public class Fire : MonoBehaviour
{
    public Camera getCamera;
    public LayerMask mask;
    [SerializeField] private float dis = 100;
    public float points = 0;
    public TextMeshProUGUI pointsText;
    public float distancePoints;
    public float deathDelay = .5f;

    private void Update()
    {
        Ray ray = getCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

       
        if (Physics.Raycast(ray, out hit, dis , mask, QueryTriggerInteraction.Ignore))
        {
            if(Input.GetMouseButtonDown(0))
            {
                MeshRenderer mesh = hit.transform.GetComponent<MeshRenderer>();
                mesh.material.color = Color.red;
                if (hit.transform.gameObject)
                {
                    Destroy(hit.transform.gameObject, deathDelay);
                    distancePoints = Vector3.Distance(getCamera.transform.position, hit.transform.position);
                    points += distancePoints;
                    pointsText.text = points.ToString();

                }
            }
        }
    }
}