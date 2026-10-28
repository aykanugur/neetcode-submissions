public class Solution {
    public bool IsValid(string s) {
        Stack<char> stack = new Stack<char>();
        
        foreach (char x in s) {
            switch (x) {
                case '(':
                    stack.Push(')');
                    break;
                case '{':
                    stack.Push('}');
                    break;
                case '[':
                    stack.Push(']');
                    break;
                default:

                    if (stack.Count == 0 || stack.Pop() != x) {
                        return false;
                    }
                    break;
            }
        }
                
        return stack.Count == 0;
    }
}