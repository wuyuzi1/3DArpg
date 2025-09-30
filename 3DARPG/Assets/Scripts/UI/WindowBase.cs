using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public abstract class WindowBase : MonoBehaviour
{
    [SerializeField] private EUIChangeMode _enterMode;
    [SerializeField] private EDirection _enterDirection;
    [SerializeField] private EUIChangeMode _exitMode;
    [SerializeField] private EDirection _exitDirection;
    [SerializeField] private float _changeTime;

    private CanvasGroup _canvasGroup;
    private RectTransform _rectTransform;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _rectTransform = transform as RectTransform;
    }

    /// <summary>
    /// 打开窗口过渡
    /// </summary>
    public virtual void OpenCross()
    {
        _canvasGroup.alpha = 1f;
        switch(_enterMode)
        {
            case EUIChangeMode.None:
                OnOpenCrossEnd();
                break;
            case EUIChangeMode.Fade:
                StartCoroutine(Fade(true));
                break;
            case EUIChangeMode.Slide:
                StartCoroutine(Slide(true));
                break;
        }
    }

    /// <summary>
    /// 关闭窗口过渡
    /// </summary>
    public virtual void CloseCross()
    {
        switch(_exitMode)
        {
            case EUIChangeMode.None:
                OnCloseCrossEnd();
                break;
            case EUIChangeMode.Fade:
                StartCoroutine(Fade(false));
                break;
            case EUIChangeMode.Slide:
                StartCoroutine(Slide(false));
                break;
        }
    }

    /// <summary>
    /// 透明度过渡
    /// </summary>
    /// <param name="isIn"></param>
    /// <returns></returns>
    protected IEnumerator Fade(bool isIn)
    {
        float endalpha = 1f;
        float startalpha = 0f;
        if(!isIn)
        {
            endalpha = 0f;
            startalpha = 1f;
        }
        float t = 0f;
        while(t<1f)
        {
            t += Time.deltaTime / _changeTime;
            _canvasGroup.alpha = Mathf.Lerp(startalpha, endalpha, t);
            yield return null;
        }
        if (isIn)
        {
            OnOpenCrossEnd();
        }
        else
        {
            OnCloseCrossEnd();
        }
        _canvasGroup.alpha = endalpha;
    }

    /// <summary>
    /// 上下进入过渡
    /// </summary>
    /// <param name="isIn"></param>
    /// <returns></returns>
    protected IEnumerator Slide(bool isIn)
    {
        Vector2 startPos = Vector2.zero;
        Vector2 endPos = Vector2.zero;
        switch(_enterDirection)
        {
            case EDirection.Up:
                if(isIn)
                {
                    startPos = new Vector2(0, Screen.height);
                    endPos = Vector2.zero;
                }
                else
                {
                    startPos = Vector2.zero;
                    endPos = new Vector2(0, Screen.height);
                }
                break;
            case EDirection.Down:
                if (isIn)
                {
                    startPos = new Vector2(0, -Screen.height);
                    endPos = Vector2.zero;
                }
                else
                {
                    startPos = Vector2.zero;
                    endPos = new Vector2(0, -Screen.height);
                }
                break;
            case EDirection.Left:
                if (isIn)
                {
                    startPos = new Vector2(-Screen.width,0);
                    endPos = Vector2.zero;
                }
                else
                {
                    startPos = Vector2.zero;
                    endPos = new Vector2(-Screen.width, 0);
                }
                break;
            case EDirection.Right:
                if (isIn)
                {
                    startPos = new Vector2(Screen.width, 0);
                    endPos = Vector2.zero;
                }
                else
                {
                    startPos = Vector2.zero;
                    endPos = new Vector2(Screen.width, 0);
                }
                break;
        }
        float t = 0f;
        _rectTransform.localPosition = startPos;
        while(t<1f)
        {
            t += Time.deltaTime/_changeTime;
            _rectTransform.localPosition = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }
        if (isIn)
        {
            OnOpenCrossEnd();
        }
        else
        {
            OnCloseCrossEnd();
        }
        _rectTransform.localPosition = endPos;
    }

    /// <summary>
    /// 打开界面过渡结束后
    /// </summary>
    protected virtual void OnOpenCrossEnd()
    {

    }

    /// <summary>
    /// 关闭界面过渡结束后
    /// </summary>
    protected virtual void OnCloseCrossEnd()
    {

    }
}

/// <summary>
/// 切换模式
/// </summary>
public enum EUIChangeMode
{
    None,
    Fade,
    Slide,
}

/// <summary>
/// 切换方向
/// </summary>
public enum EDirection
{
    Up,
    Down,
    Left,
    Right,
}
