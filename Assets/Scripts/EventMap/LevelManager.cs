using UnityEngine;
using UnityEngine.InputSystem.XR;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance
    {
        get
        {
            return instance;
        }
    }
    private static LevelManager instance = null;
    void Awake()
    {
        if (instance)
        {
            DestroyImmediate(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public int currentLevelID { get; private set; } = 0;
}
