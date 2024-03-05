namespace AcceptanceTests.Common;

public abstract class BaseStepsDefinition
{
    public ScenarioContext Context { get; }
    public TestEnvironment TestEnvironment => Context.Get<TestEnvironment>();

    protected BaseStepsDefinition(ScenarioContext context)
    {
        Context = context;
    }

    protected T GetService<T>()
    {
        var service = (T?)TestEnvironment.ServiceProvider.GetService(typeof(T));
        return service is null ? throw new Exception($"No service of type {typeof(T).Name} was found.") : service;
    }
}