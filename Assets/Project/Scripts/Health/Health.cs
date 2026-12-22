using System;
using UnityEngine;

public class Health
{
    private float _currentValue;
    public float _maxValue;

    public float CurrentValue => _currentValue;
    public float MaxValue => _maxValue;

    public event Action<float> OnChangeHealth;

    public Health(float maxHealth, float currentHealth)
    {
        _maxValue = maxHealth;
        _currentValue = Mathf.Clamp(currentHealth, 0, _maxValue);
    }

    public Health(float maxHealth) : this(maxHealth, maxHealth) { }

    public void Initialize(float currentHealth)
    {
        _currentValue = currentHealth;
        OnChangeHealth?.Invoke(currentHealth);
    }

    public void Add(float value)
    {
        if (value < 0) return;

        _currentValue = Mathf.Min(_currentValue + value, _maxValue);
        OnChangeHealth?.Invoke(_currentValue);
    }

    public void Substract(float value)
    {
        if (value < 0) return;

        _currentValue = Mathf.Max(_currentValue - value, 0);
        OnChangeHealth?.Invoke(_currentValue);
    }
}