using System;
using System.Collections.Generic;

public class MinStack {
    private Stack<(int val, int min)> _stack;

    public MinStack() {
        _stack = new Stack<(int val, int min)>();
    }
    
    public void Push(int val) {
        if (_stack.Count == 0) {
            _stack.Push((val, val));
        } else {
            int currentMin = Math.Min(val, _stack.Peek().min);
            _stack.Push((val, currentMin));
        }
    }
    
    public void Pop() {
        _stack.Pop();
    }
    
    public int Top() {
        return _stack.Peek().val;
    }
    
    public int GetMin() {
        return _stack.Peek().min;
    }
}