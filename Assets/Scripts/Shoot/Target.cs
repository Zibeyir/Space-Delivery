using UnityEngine;

public enum TargetType
{
    Enemy,      // Q?rm?z? (Vurmaq üçün)
    DeliveryZone // Ya??l (Çatd?rmaq üçün)
}

public class Target : MonoBehaviour
{
    [Header("Settings")]
    public TargetType targetType;
    public int scoreValue = 100;

    [Header("Visual Feedback")]
    [SerializeField] private Renderer meshRenderer;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material glowMaterial; // Glow (Parlayan) material? bura at

    private bool isLocked = false;

    // Detector bu funksiyan? ça??racaq
    public void SetLockedState(bool locked)
    {
        if (isLocked == locked) return; // Eyni v?ziyy?tdirs?, heç n? etm?
        isLocked = locked;
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (meshRenderer != null)
        {
            meshRenderer.material = isLocked ? glowMaterial : normalMaterial;
        }
    }

    public void OnHit(GameObject _gameObject)
    {
        Destroy(_gameObject);
        // Burada partlay?? effekti v? ya s?s ?lav? ed? bil?rik
        Debug.Log($"{targetType} hit! Score + {scoreValue}");
        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(scoreValue,transform.position,targetType);
        if(GetComponent<MovingTarget>()) GetComponent<MovingTarget>().enabled=false;
        Destroy(this.gameObject);
    }


}