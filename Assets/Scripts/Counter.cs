using System;
using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField, Range(0.001f, 10f)] private float _interval;
    [SerializeField] private InputUser _inputUser;

    private Coroutine _coroutine;
    private WaitForSecondsRealtime _test;

    private int _counter = 0;

    public event Action<int> CountChanged;

    private void Start()
    {
        _test = new WaitForSecondsRealtime(_interval);

        if (_inputUser != null)
            _inputUser.couroutineChange += ToggleCoroutine;
    }

    private void RestartCoroutine()
    {
        _coroutine = StartCoroutine(WaitIntervalForCounter(_interval));
    }

    private void StopCoroutine()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);
    }

    private void ToggleCoroutine(bool isCoroutineRun)
    {
        if (isCoroutineRun)
        {
            RestartCoroutine();
        }
        else
        {
            StopCoroutine();
        }
    }

    private IEnumerator WaitIntervalForCounter(float interval)
    {
        while (enabled)
        {
            yield return _test;

            _counter++;

            CountChanged?.Invoke(_counter);
        }
    }
}