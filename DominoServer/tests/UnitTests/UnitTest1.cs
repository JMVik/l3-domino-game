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

    [Fact]
    public void Test3()
    {
        //Check.That(new TestCommon(5).A).IsEqualTo(5);
    }
}