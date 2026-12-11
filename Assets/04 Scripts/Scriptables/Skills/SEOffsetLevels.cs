using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SE_OL_Name", menuName = "Scriptable Objects/Skills/Effects/Offset Levels")]
public class SEOffsetLevels : SkillEffect
{
    public LevelOffset[] levelOffsets;

    [Serializable]
    public class LevelOffset
    {
        [Tooltip("Palier à offset.")]
        public int level;
        
        [Tooltip("Offset (est additionné au niveau actuel du palier. Pour le baisser, mettre une valeur négative.")]
        public float offset;
    }
    
    public override SkillEffectInstance Instance() => new SEOffsetLevelsInstance(this);
}

public class SEOffsetLevelsInstance : SkillEffectInstance<SEOffsetLevels>
{
    public SEOffsetLevelsInstance(SEOffsetLevels data) : base(data)
    {
        foreach (SEOffsetLevels.LevelOffset levelOffset in _data.levelOffsets)
        {
            SkillManager.Instance.AddLevelOffset(levelOffset.level, levelOffset.offset);
        }
    }

    public override void Clear()
    {
        SkillManager.Instance.ResetLevelOffsets();
    }
}