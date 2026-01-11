using System;
using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField, Range(0.001f, 10f)] private float _interval;
    [SerializeField] private InputUser _inputUser;

    private Coroutine _coroutine;
    private WaitForSeconds _delayCount;

    private int _counter = 0;
    private bool _isCoroutineRun = false;

    public event Action<int> CountChanged;

    private void OnEnable()
    {
        _inputUser.ToggleCounterPressed += ToggleCoroutine;
    }

    private void Start()
    {
        _delayCount = new WaitForSeconds(_interval);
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

    private void ToggleCoroutine()
    {
        if (_isCoroutineRun)
        {
            _isCoroutineRun = false;
            StopCoroutine();
        }
        else
        {
            _isCoroutineRun = true;
            RestartCoroutine();
        }
    }

    private IEnumerator WaitIntervalForCounter(float interval)
    {
        while (enabled)
        {
            yield return _delayCount;

            _counter++;

            CountChanged?.Invoke(_counter);
        }
    }

    private void OnDisable()
    {
        _inputUser.ToggleCounterPressed -= ToggleCoroutine;
    }
}