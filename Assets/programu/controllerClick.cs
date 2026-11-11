using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class ControllerClick : MonoBehaviour
{
    [Header("決定ボタンの番号")]
    [SerializeField] private int buttonNumber = 2;

    void Update()
    {
        // コントローラーの決定ボタンが押された瞬間
        KeyCode buttonKey =
            (KeyCode)((int)KeyCode.JoystickButton0 + buttonNumber);

        if (Input.GetKeyDown(buttonKey))
        {
            ClickUIAtCursor();
        }
    }

    void ClickUIAtCursor()
    {
        // EventSystemが存在するか確認
        if (EventSystem.current == null)
        {
            Debug.LogWarning("EventSystemがありません。");
            return;
        }

        // 現在のマウスカーソル位置でUIを検索
        PointerEventData pointerData =
            new PointerEventData(EventSystem.current);

        pointerData.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        // カーソルの下にあるUIボタンを探す
        foreach (RaycastResult result in results)
        {
            Button targetButton =
                result.gameObject.GetComponent<Button>();

            if (targetButton == null)
            {
                targetButton =
                    result.gameObject.GetComponentInParent<Button>();
            }

            if (targetButton != null && targetButton.interactable)
            {
                targetButton.onClick.Invoke();

                Debug.Log("ボタンをクリックしました: "
                          + targetButton.name);

                return;
            }
        }

        Debug.Log("カーソル位置にUIボタンがありません。");
    }
}
