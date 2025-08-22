namespace H2OOP;
public delegate int CalcFunction(int a, int b);
public class Calculator
{
    Dictionary<char, CalcFunction> _operations = new();
    public void InsertOperation(char op, CalcFunction func)
    {
        _operations[op] = func;
    }
    public int Perform(char op, int a, int b)
    {
        //6. Find and invoke method
        return 0;
    }
}