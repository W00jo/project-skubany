using System;

public class Val<T>
{
    private T m_value;
    
    public T Value
    {
        get => m_value;
        set
        {
            m_value = value;
            OnValueChanged?.Invoke(m_value);
        }
    }

    public Action<T> OnValueChanged;

    public Val(T value)
    {
        m_value = value;
    }
}
