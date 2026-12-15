using System;
using System.Collections.Generic;
using System.Linq;

public class Solution {
    public int EvalRPN(string[] tokens) {
        var mystack = new Stack<int>();
        string[] operators = { "+", "-", "*", "/" };

        for (int i = 0; i < tokens.Length; i++) {
            var token = tokens[i];

            if (operators.Contains(token)) {
                // LIFO sırası nedeniyle ilk çıkan sağdaki, ikinci çıkan soldaki sayıdır
                int right = mystack.Pop();
                int left = mystack.Pop();
                int result = 0;

                switch (token) {
                    case "+":
                        result = left + right;
                        break;
                    case "-":
                        result = left - right;
                        break;
                    case "*":
                        result = left * right;
                        break;
                    case "/":
                        result = left / right;
                        break;
                }

                mystack.Push(result);
            } else {
                if (int.TryParse(token, out int number)) {
                    mystack.Push(number);
                }
            }
        }

        return mystack.Pop();
    }
}
