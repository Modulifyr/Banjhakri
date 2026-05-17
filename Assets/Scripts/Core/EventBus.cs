using System;
using System.Collections.Generic;
using UnityEngine;

public static class EventBus
{
    private static readonly Dictionary<Type, Delegate> _events = new Dictionary<Type, Delegate>();

    public static void Subscribe<T>(Action<T> handler)
    {
        var type = typeof(T);
        if (_events.TryGetValue(type, out var existing))
        {
            _events[type] = Delegate.Combine(existing, handler);
        }
        else
        {
            _events[type] = handler;
        }
    }

    public static void Unsubscribe<T>(Action<T> handler)
    {
        var type = typeof(T);
        if (_events.TryGetValue(type, out var existing))
        {
            _events[type] = Delegate.Remove(existing, handler);
            if (_events[type] == null)
                _events.Remove(type);
        }
    }

    public static void Publish<T>(T eventData)
    {
        var type = typeof(T);
        if (_events.TryGetValue(type, out var handler))
        {
            ((Action<T>)handler)?.Invoke(eventData);
        }
    }
}

public static class EventBusExtensions
{
    public static IDisposable Subscribe<T>(this MonoBehaviour mb, Action<T> handler)
    {
        EventBus.Subscribe(handler);
        return new Unsubscriber<T>(handler);
    }

    private class Unsubscriber<T> : IDisposable
    {
        private readonly Action<T> _handler;
        public Unsubscriber(Action<T> handler) => _handler = handler;
        public void Dispose() => EventBus.Unsubscribe(_handler);
    }
}