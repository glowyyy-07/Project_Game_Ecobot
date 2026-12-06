using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ClickDebugger : MonoBehaviour
{
    private void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        var data = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.ReadValue()
        };

        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);

        if (results.Count == 0)
            Debug.Log("Klik: tidak mengenai UI apa pun");

        for (int i = 0; i < results.Count; i++)
            Debug.Log($"Klik #{i}: {results[i].gameObject.name}", results[i].gameObject);
    }
}