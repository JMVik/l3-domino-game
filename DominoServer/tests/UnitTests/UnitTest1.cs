namespace UnitTests;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        Check.That(true).IsTrue();
    }

    [Fact]
    public void Test2()
    {
        Check.That(false).IsFalse();
    }
}