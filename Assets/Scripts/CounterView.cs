using UnityEngine;
using UnityEngine.UI;

public class CounterView : MonoBehaviour
{
    [SerializeField] private Text _text;
    [SerializeField] private Counter _counter;

    private void Start()
    {
        if (_counter != null)
        {
            _counter.CountChanged += ShowTime;
        }
    }

    private void ShowTime(int time)
    {
        _text.text = time.ToString();
    }

    private void OnDestroy()
    {
        if (_counter != null)
        {
            _counter.CountChanged -= ShowTime;
        }
    }
}