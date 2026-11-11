using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseCursor : MonoBehaviour
{
    public Texture2D normalcursor;
    public Texture2D attackrcursor;

    public Vector2 hotspot = new Vector2(5,10);
    // Start is called before the first frame update
    void Start()
    {
        Cursor.SetCursor(
            normalcursor,
                hotspot,
                CursorMode.Auto
        );
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.JoystickButton2))
        {
            Cursor.SetCursor(
            attackrcursor,
            hotspot,
            CursorMode.Auto
            );
        }

        if (Input.GetMouseButtonUp(0)||Input.GetKeyUp(KeyCode.JoystickButton2))
        {
            Cursor.SetCursor(
            normalcursor,
            hotspot,
            CursorMode.Auto
            );
        }
    }
}
