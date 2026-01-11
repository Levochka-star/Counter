using UnityEngine;
using UnityEngine.UI;

public class CounterView : MonoBehaviour
{
    [SerializeField] private Text _text;
    [SerializeField] private Counter _counter;

    private void OnEnable()
    {
        _counter.CountChanged += ShowTime;
    }

    private void ShowTime(int time)
    {
        _text.text = time.ToString();
    }

    private void OnDisable()
    {
        _counter.CountChanged -= ShowTime;
    }
}