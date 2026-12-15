using UnityEngine;

public class FightDataTransfer : MonoBehaviour
{
    public static FightDataTransfer Instance;
    
    [field:SerializeField] public FightData fightData { get; private set; }

    public void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
            Instance = this;
        }
    }

    public void SetData(FightData data)
    {
        fightData = data;
    }
}
