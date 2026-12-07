using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UIEventMap : MonoBehaviour
{
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private GameObject buttonContainer;
    [SerializeField] private Canvas UIBluepringCanva;
    private int nbButton;

    [SerializeField] private Canvas canvas;

    public UnityEvent<int> onButtonSelected;

    public static UIEventMap Instance
    {
        get
        {
            return instance;
        }
    }
    private static UIEventMap instance = null;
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
    public void DisableInterface()
    {
        GraphEditorUI.Instance.catcher.pickingMode = PickingMode.Position;
        canvas.enabled = false;
    }

    private void ShowInterface()
    {
        GraphEditorUI.Instance.catcher.pickingMode = PickingMode.Ignore;
        canvas.enabled = true;
    }

    private void Start()
    {
        onButtonSelected.AddListener(LevelManager.Instance.OnNextEventSelected);
    }

    private void AddButton(int index, string text)
    {
        GameObject obj = Instantiate(buttonPrefab, buttonContainer.transform);

        obj.SetActive(true);

        foreach (var component in obj.GetComponentsInChildren<Graphic>(true))
        {
            component.enabled = true;
        }

        UnityEngine.UI.Button newButton = obj.GetComponent<UnityEngine.UI.Button>();
        TMP_Text buttonText = newButton.GetComponentInChildren<TMP_Text>();
        if (buttonText != null)
            buttonText.text = text;
        newButton.onClick.AddListener(() =>
        {
            Debug.Log("button pressed");
            onButtonSelected.Invoke(index);
        });
        
    }

    public void GenerateEventMapInterface(List<MapEventNode> events)
    {
        ShowInterface();
        foreach (Transform child in buttonContainer.transform)
        {
            if (child.GetComponent<UnityEngine.UI.Button>() != null)
                Destroy(child.gameObject);
        }

        int i = 0;
        foreach (var ev in events)
        {
            
            string text ="";
            if (ev.eventType == MapEventType.BATTLE)
            {
                text = "Normal Battle";
            }
            if (ev.eventType == MapEventType.HARD_BATTLE)
            {
                text = "Hard Battle";
            }
            AddButton(i, text);
            i++;

        }

        Debug.Log(EventSystem.current);
        


    }
    public bool IsPointerOverUI()
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();

        GraphicRaycaster raycaster = canvas.GetComponent<GraphicRaycaster>();

        if (raycaster == null)
            return false;

        raycaster.Raycast(pointerData, results);

        return results.Count > 0;
    }

}
