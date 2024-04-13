namespace Application.Interfaces;

public interface IChronometer
{
    void StartFrame();
    void EndFrame();

    // To be called after EndFrame
    TimeSpan GetTimedElapsed();
}
