using System.Collections.Generic;
using SaintsField;
using SaintsField.Playa;
using UnityEngine;

public class TestSaintsField : MonoBehaviour
{
    //====================================================
    // Label
    //====================================================

    [SepTitle("Basic")]

    public int normalInt = 10;

    [ReadOnly]
    public int readOnlyInt = 100;

    [Required]
    [SerializeField]
    private GameObject target;

    //====================================================
    // Info
    //====================================================

    [SepTitle("Info")]

    [InfoBox("SaintsFieldのInfoBoxです。")]
    public int sampleValue;

    //====================================================
    // Range
    //====================================================

    [SepTitle("Range")]

    [ProgressBar(0, 100)]
    public int hp = 75;

    [MinValue(0)]
    public float speed = 5;

    [MinMaxSlider(0f, 100f)]
    public Vector2 damageRange = new(20, 60);

    //====================================================
    // Enable / Disable
    //====================================================

    [SepTitle("Enable / Disable")]

    public bool advancedMode;

    [EnableIf(nameof(advancedMode))]
    public float attack = 30;

    [DisableIf(nameof(advancedMode))]
    public float defense = 10;

    //====================================================
    // Show / Hide
    //====================================================

    [SepTitle("Show / Hide")]

    [ShowIf(nameof(advancedMode))]
    public string advancedText = "Advanced";

    [HideIf(nameof(advancedMode))]
    public string beginnerText = "Beginner";

    //====================================================
    // Dropdown
    //====================================================

    [SepTitle("Dropdown")]

    [Dropdown(nameof(GetWeaponList))]
    public string weapon;

    private IEnumerable<string> GetWeaponList()
    {
        yield return "Sword";
        yield return "Bow";
        yield return "Spear";
        yield return "Magic";
    }

    //====================================================
    // Auto GetComponent
    //====================================================

    [SepTitle("Auto Get")]

    [GetComponent]
    public Rigidbody rb;

    [GetComponentInChildren]
    public Collider childCollider;

    [GetMainCamera]
    public Camera mainCamera;

    //====================================================
    // Color
    //====================================================

    [SepTitle("GUI Color")]

    [GUIColor(0.5f, 1f, 0.5f)]
    public string greenText = "Green";

    //====================================================
    // Buttons
    //====================================================

    [Button]
    private void Damage()
    {
        hp = Mathf.Max(0, hp - 10);
    }

    [Button]
    private void Heal()
    {
        hp = Mathf.Min(100, hp + 10);
    }

    [Button]
    private void SpawnCube()
    {
        GameObject.CreatePrimitive(PrimitiveType.Cube)
            .transform.position = Random.insideUnitSphere * 3f;
    }

    //====================================================
    // Show Property
    //====================================================

    [ShowInInspector]
    public float HpRate => hp / 100f;
}