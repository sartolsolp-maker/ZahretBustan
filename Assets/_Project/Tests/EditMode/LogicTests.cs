using NUnit.Framework;

namespace Zahret.Tests
{
    public class LogicTests
    {
        [Test] public void Driving() { LogicChecks.Driving(); }
        [Test] public void Traffic() { LogicChecks.Traffic(); }
        [Test] public void Save() { LogicChecks.Save(); }
        [Test] public void Economy() { EconomyChecks.Run(); }
    }
}
