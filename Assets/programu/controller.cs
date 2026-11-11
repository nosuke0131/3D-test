
using UnityEngine;
using System.Runtime.InteropServices;

public class Controller : MonoBehaviour
{
    // Windowsのカーソル位置
    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT point);

    [DllImport("user32.dll")]
    private static extern bool SetCursorPos(int X, int Y);

    [Header("カーソル設定")]
    private float cursorSpeed = 900f;
    [SerializeField] private float deadZone = 0.2f;

    // 小数点以下の移動量を保持する
    private float remainderX;
    private float remainderY;

    void Update()
    {
        // 左スティック入力
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        // デッドゾーン
        if (Mathf.Abs(x) < deadZone) x = 0f;
        if (Mathf.Abs(y) < deadZone) y = 0f;

        if (x == 0f && y == 0f)
            return;

        // Windows上の実際のカーソル位置を取得
        if (!GetCursorPos(out POINT point))
            return;

        // 1フレームあたりの移動量を計算
        remainderX += x * cursorSpeed * Time.unscaledDeltaTime;
        remainderY -= y * cursorSpeed * Time.unscaledDeltaTime;

        int moveX = Mathf.RoundToInt(remainderX);
        int moveY = Mathf.RoundToInt(remainderY);

        // 小数点以下の移動量を次のフレームに持ち越す
        remainderX -= moveX;
        remainderY -= moveY;

        // 現在位置から少しずつ移動
        SetCursorPos(
            point.X + moveX,
            point.Y + moveY
        );


    }
}
