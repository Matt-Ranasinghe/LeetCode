using System.Text;

public class Solution {
    public string ResultingString(string s) {
        Stack<char> stack = new Stack<char>();
        int n = s.Length;
        for(int i = 0; i < n; i++){
            if(stack.Count > 0){
                char top = stack.Peek();
                if(s[i] == top + 1 || s[i] == top - 1){
                    stack.Pop();
                }
                else if((s[i] == 'z' && top == 'a') || (s[i] == 'a' && top == 'z')){
                    stack.Pop();
                }
                else stack.Push(s[i]);
            }
            else stack.Push(s[i]);
        }
        Stack<char> reverse = new Stack<char>();
        StringBuilder sb = new StringBuilder();
        while(stack.Count > 0) reverse.Push(stack.Pop());
        while(reverse.Count > 0) sb.Append(reverse.Pop());
        return sb.ToString();
    }
}