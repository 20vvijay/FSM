// See https://aka.ms/new-console-template for more information

namespace FSM;

using System.Text.RegularExpressions;

public static class Program
{
    public static void Main(string[] args)
    {
        string input = Console.ReadLine();
        Regex regex = new Regex("^(0|1)+$");

        while (regex.IsMatch(input))
        {
            IState currentState;
            S0 s0 = new S0();
            S1 s1 = new S1();
            S2 s2 = new S2();
            currentState = s0;
            s0.s1 = s1;
            s0.s2 = s2;
            s1.s2 = s2;
            s2.s1 = s1;


            for (var index = 0; index < input.Length; index++)
            {
                (currentState, bool result) = currentState.Accept(input[index]);
                Console.WriteLine(result ? '1' : '0');
                Console.WriteLine(currentState);
            }

            input = Console.ReadLine();
        }
    }

}

public interface IState
{
    (IState, bool) Accept(char input);

}

public class S0 : IState
{
    public IState s1;
    public IState s2;
    public (IState, bool) Accept(char input)
    {
        if (input == '0')
        {
            return (s1, false);
        }
        else if (input == '1')
        {
            return (s2, false);
        }

        throw new Exception();
    }
}

public class S1 : IState
{
    public IState s2;
    public (IState, bool) Accept(char input)
    {

        if (input == '0')
        {
            return (this, false);
        }
        else if (input == '1')
        {
            return (s2, true);
        }

        throw new Exception();
    }
}

public class S2 : IState
{
    public IState s1;
    public (IState, bool) Accept(char input)
    {

        if (input == '0')
        {
            return (s1, true);
        }
        else if (input == '1')
        {
            return (this, false);
        }

        throw new Exception();
    }
}