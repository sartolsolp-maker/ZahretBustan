using System;
using Zahret.Logic;
using Zahret.Tests;

static class TestRunner
{
    static int Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "shape")
        {
            string line;
            while ((line = Console.ReadLine()) != null) Console.WriteLine(ArabicText.Fix(line));
            return 0;
        }
        EconomyChecks.Run(); LogicChecks.Driving(); LogicChecks.Traffic(); LogicChecks.Save();
        Console.WriteLine("Logic checks passed: Driving, Traffic, Save, Economy");
        return 0;
    }
}
