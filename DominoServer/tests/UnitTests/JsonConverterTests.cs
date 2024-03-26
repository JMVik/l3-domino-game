using DominoCommon.com.domino.common.Scripts.ExtensionMethods;

namespace UnitTests;

public class JsonConverterTests
{
    [Fact]
    public void MustConvertCorrectly()
    {
        string base64 = new TestObj(5, "test@gmail.com").ToJson();
        TestObj testObj = base64.FromJsonToObject<TestObj>();
        Check.That(testObj.A).IsEqualTo(5);
        Check.That(testObj.B).IsEqualTo("test@gmail.com");
    }

    public class TestObj(int a, string b)
    {
        public int A { get; set; } = a;
        public string B { get; set; } = b;
    }
}
