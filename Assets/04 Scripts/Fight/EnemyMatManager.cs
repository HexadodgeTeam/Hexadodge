using UnityEngine;

public class EnemyMatManager : MonoBehaviour
{
    private static readonly string[] ColoredBools = new[]
    {
        "_Color_A_Is_Colored",
        "_Color_B_Is_Colored",
        "_Color_C_Is_Colored",
        "_Color_D_Is_Colored",
        "_Color_E_Is_Colored",
        "_Color_F_Is_Colored"
    };

    private Material _mat;

    public void Init(Material mat, bool fill)
    {
        _mat = mat;

        // Disable all colors on start.
        foreach (string coloredBool in ColoredBools)
        {
            _mat.SetFloat(coloredBool, fill ? 1f : 0f);
        }
    }
    
    public void Paint(int colorIndex)
    {
        // Enable color.
        _mat.SetFloat(ColoredBools[colorIndex], 1f);
    }
}
