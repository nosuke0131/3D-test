using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class CameraManeger : MonoBehaviour
{
    //キャラが動くときのカメラの座標x=0,y=5.0,z=-12.5
    //ダイスを振るときのカメラの座標x=0,y=5.5,z=-14.5
    Vector3 CameraPos= Vector3.zero;

    float moveposY = 0.5f, moveposZ = 1.5f;

    [SerializeField] public Transform MainCamera;
    public void CameraRotsion()
    {
        StartCoroutine(CameraRot_DiceActin());
        Debug.Log("CameraOK");
    }

    public void kyaraAction()
    {
        StartCoroutine(CameraRot_playerActin());
        Debug.Log("きゃらOK dayo");
    }

    IEnumerator CameraRot_DiceActin()//ダイスを振る用に角度変更
    {
        float nowTime = 0f;
        float totalTime = 0.3f;
        Quaternion start = MainCamera.localRotation;//最初の角度
        Quaternion end = Quaternion.Euler(20, 0, 0);//目標の角度

        Vector3 startPos=MainCamera.localPosition;  //最初の位置
        Vector3 endPos=new Vector3(startPos.x, startPos.y+ moveposY, startPos.z- moveposZ);  //目標の位置


        while (nowTime < totalTime)
        {
            nowTime += Time.deltaTime;
            float t = nowTime / totalTime;

            MainCamera.localRotation = Quaternion.Lerp(start, end, t);
            MainCamera.localPosition = Vector3.Lerp(startPos,endPos,t);
            yield return null;
        }
        MainCamera.localRotation = end;
    }
    IEnumerator CameraRot_playerActin()//キャラが動く用に角度変更
    {
        float nowTime = 0f;
        float totalTime = 0.3f;
        Quaternion start = MainCamera.localRotation;//最初の角度
        Quaternion end = Quaternion.Euler(40, 0, 0);//目標の角度

        Vector3 startPos = MainCamera.localPosition;  //最初の位置
        Vector3 endPos = new Vector3(startPos.x, startPos.y - moveposY, startPos.z + moveposZ);  //目標の位置


        while (nowTime < totalTime)
        {
            nowTime += Time.deltaTime;
            float t = nowTime / totalTime;

            MainCamera.localRotation = Quaternion.Lerp(start, end, t);
            MainCamera.localPosition = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
        GameObject play = GameObject.Find("character");
        character player = play.GetComponent<character>();
        player.CameraOK = true;
        Debug.Log("カメラ動き切った");
        MainCamera.localRotation = end;
    }
}
