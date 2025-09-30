using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoSingleton<UIManager>
{
    private Dictionary<EUIType, string> _pathDic;
    private Dictionary<EUIType, WindowBase> _cacheDic;
    private Dictionary<EUIType, WindowBase> _openDic;

    private Transform _lowLayer;
    private Transform _normalLayer;
    private Transform _highLayer;

    private Stack<WindowBase> _windowLowStack;
    private Stack<WindowBase> _windowNormalStack;
    private Stack<WindowBase> _windowHighStack;

    public override void Init()
    {
        _pathDic = new Dictionary<EUIType, string>();
        _cacheDic = new Dictionary<EUIType, WindowBase>();
        _openDic = new Dictionary<EUIType, WindowBase>();
        _windowLowStack = new Stack<WindowBase>();
        _windowNormalStack = new Stack<WindowBase>();
        _windowHighStack = new Stack<WindowBase>();
    }

    protected new void Awake()
    {
        base.Awake();
        _lowLayer = transform.Find("Bottom");
        _normalLayer = transform.Find("Middle");
        _highLayer = transform.Find("Front");
    }

    public void OpenWindow(EUIType uitype)
    {
        if(_openDic.ContainsKey(uitype))
        {
            return;
        }
        WindowBase windowBase = null;
        if(_cacheDic.ContainsKey(uitype))
        {
            windowBase = _cacheDic[uitype];
        }
        else
        {
            GameObject windowResGo = Resources.Load<GameObject>(_pathDic[uitype]);
            windowResGo = GameObject.Instantiate(windowResGo);
            windowBase = windowResGo.GetComponent<WindowBase>();
            _cacheDic.Add(uitype,windowBase);
        }
        _openDic.Add(uitype, windowBase);
        windowBase.OpenCross();
    }

    public void CloseWindow()
    {

    }
}
public enum EUIType
{
    GameMainWindow,
}
