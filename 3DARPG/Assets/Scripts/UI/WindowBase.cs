using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public abstract class WindowBase : MonoBehaviour
{
    [SerializeField] private EUIChangeMode _enterMode;
    [SerializeField] private Direction _enterDirection;
    [SerializeField] private EUIChangeMode _exitMode;
    [SerializeField] private Direction _exitDirection;
    [SerializeField] private float _changeTime;

    private CanvasGroup _canvasGroup;
    private RectTransform _rectTransform;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _rectTransform = transform as RectTransform;
    }

    public virtual void Open()
    {
        _canvasGroup.alpha = 1f;
        switch(_enterMode)
        {
            case EUIChangeMode.None:
                break;
            case EUIChangeMode.Fade:
                StartCoroutine(Fade(true));
                break;
            case EUIChangeMode.Slide:
                StartCoroutine(Slide(true));
                break;
        }
    }

    public virtual void Close()
    {
        switch(_exitMode)
        {
            case EUIChangeMode.None:
                break;
            case EUIChangeMode.Fade:
                StartCoroutine(Fade(false));
                break;
            case EUIChangeMode.Slide:
                StartCoroutine(Slide(false));
                break;
        }
    }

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
        while(t<1)
        {
            t += Time.deltaTime / _changeTime;
            _canvasGroup.alpha = Mathf.Lerp(startalpha, endalpha, t);
            yield return null;
        }
        _canvasGroup.alpha = endalpha;
    }

    protected IEnumerator Slide(bool isIn)
    {
        Vector2 startPos = Vector2.zero;
        Vector2 endPos = Vector2.zero;
        switch(_enterDirection)
        {
            case Direction.Up:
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
            case Direction.Down:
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
            case Direction.Left:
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
            case Direction.Right:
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
        while(t<1)
        {
            t += Time.deltaTime/_changeTime;
            _rectTransform.localPosition = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }
        _rectTransform.localPosition = endPos;
    }
}

public enum EUIChangeMode
{
    None,
    Fade,
    Slide,
}

public enum Direction
{
    Up,
    Down,
    Left,
    Right,
}
