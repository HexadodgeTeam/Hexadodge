using UnityEngine;

[CreateAssetMenu(fileName = "SE_AIT_Name", menuName = "Scriptable Objects/Skills/Effects/Amplified Impact Type")]
public class SEAmplifiedImpactType : SkillEffect
{
    public enum AmplifyType
    {
        Add,
        Multiply
    }
    
    [Tooltip("Type d'impact qui est \"amplifié\". None et Passive n'ont aucun effet.")]
    public BulletProperties.ImpactType impactType = BulletProperties.ImpactType.Heal;

    [Tooltip("Type d'amplification.\nAdd : la valeur est ajoutée.\nMultiply : la valeur est multipliée.")]
    public AmplifyType amplifyType = AmplifyType.Add;

    [Tooltip("Valeur d'amplification. Exemple : (Heal, Add, 1) donne 2 coeur en plus pour chaque heal de 1 de " +
             "puissance d'impact ramassé.")]
    public int amplifyValue = 1;
    
    public override SkillEffectInstance Instance() => new SEAmplifiedImpactTypeInstance(this);
}

public class SEAmplifiedImpactTypeInstance : SkillEffectInstance<SEAmplifiedImpactType>
{
    public SEAmplifiedImpactTypeInstance(SEAmplifiedImpactType data) : base(data)
    {
        SkillManager.Instance.AddAmplifiedImpactTypeSE(data);
    }

    public override void Clear()
    {
        SkillManager.Instance.ClearAmplifiedImpactTypeSEs();
    }
}