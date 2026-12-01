using UnityEngine;

public class EnemyMatManager : MonoBehaviour
{
    private static readonly string[] ColoredBools = new[]
    {
        "_Color_A_Is_Colored",
        "_Color_B_Is_Colored",
        "_Color_C_Is_Colored",
        "_Color_D_Is_Colored",
        "_Color_F_Is_Colored"
    };

    private static readonly int IsComplete = Shader.PropertyToID("_isComplete");
    private static readonly int IsLocked = Shader.PropertyToID("_isLocked");

    private Material _mat;

    public void Init(Material mat, bool fill, bool fight)
    {
        _mat = mat;

        foreach (string coloredBool in ColoredBools)
        {
            _mat.SetFloat(coloredBool, fill ? 1f : 0f);
        }
        
        if (fight)
        {
            _mat.SetFloat(IsLocked, 0f);
            _mat.SetFloat(IsComplete, 1f);
        }
    }

    public void Clear()
    {
        _mat.SetFloat(IsComplete, 0f);
        foreach (string coloredBool in ColoredBools)
        {
            _mat.SetFloat(coloredBool, 0f);
        }
    }
    
    public void Paint(int colorIndex)
    {
        // Enable color.
        _mat.SetFloat(ColoredBools[colorIndex], 1f);
    }
}
