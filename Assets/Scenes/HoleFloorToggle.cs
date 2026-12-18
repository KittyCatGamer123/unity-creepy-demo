using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class HoleFloorToggle : MonoBehaviour
{
    private bool Activated = false;

    [SerializeField] private Transform CeilingRef;
    [SerializeField] private Vector3 CeilingStartPos = new Vector3(0,7.5f,0);
    [SerializeField] private Vector3 CeilingEndPos = new Vector3(0,43f,0);
    [SerializeField] private float CeilingLiftTime = 5f;

    void Start()
    {
        CeilingRef.localPosition = CeilingStartPos;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (Activated) return;

        if (other.gameObject.CompareTag("Interactable"))
        {
            Activated = true;
            OnActivate();
        }
    }

    private void OnActivate()
    {
        gameObject.GetComponent<MeshRenderer>().material.color = Color.green;
        StartCoroutine(MoveCeil());
    }

    private IEnumerator MoveCeil()
    {
        float elapsedTime = 0f;
        while (elapsedTime < CeilingLiftTime)
        {
            float t = elapsedTime / CeilingLiftTime;
            CeilingRef.localPosition = Vector3.Lerp(CeilingStartPos, CeilingEndPos, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        CeilingRef.localPosition = CeilingEndPos;
    }
}
