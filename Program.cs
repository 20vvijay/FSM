// See https://aka.ms/new-console-template for more information

namespace FSM;

public static class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(NandGate(Console.ReadLine()));
    }

    public static bool NandGate(string binaryString)
    {
        bool nandResult = false;
        for (int i = 0; i < binaryString.Length - 1; i++)
        {
            if (binaryString[i] == '0')
            {
                if (binaryString[i+1] == '1')
                {
                    nandResult = true;
                }
                else
                {
                    nandResult = false;
                }
            }
            else if (binaryString[i] == '1')
            {
                if (binaryString[i + 1] == '0')
                {
                    nandResult = true;
                }
                else
                {
                    nandResult = false;
                }
            }
        }
        return nandResult;
    }
}

