using System;
using System.Collections.Concurrent;
using UnityEngine;

public class MainThreadDispatcher : MonoBehaviour {
    private static readonly ConcurrentQueue<Action> _executionQueue = new ConcurrentQueue<Action>();

    protected void Update() {
        while (_executionQueue.TryDequeue(out var action)) {
            try {
                action?.Invoke();
            } catch (Exception ex) {
                Debug.LogException(ex);
            }
        }
    }

    public static void Enqueue(Action action) {
        if (action == null)
            return;
        _executionQueue.Enqueue(action);
    }
    public static void ClearMessage() {
        _executionQueue.Clear();
    }
}