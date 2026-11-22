namespace LogVue.Services.Hosting;

/// <summary>
/// Signals when LogVue's tables are ready. The sink is created with the logger, well before the
/// host runs migrations, and events logged in that window must wait rather than fail.
/// </summary>
public sealed class LogVueDatabaseState
{
    private readonly TaskCompletionSource<bool> ready = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Completes with <c>true</c> once the tables exist, or <c>false</c> if they never will.</summary>
    public Task<bool> Ready => ready.Task;

    /// <summary>Completes <see cref="Ready"/> with <see langword="true"/>. A later call does nothing.</summary>
    public void MarkReady() => ready.TrySetResult(true);

    /// <summary>Completes <see cref="Ready"/> with <see langword="false"/>. A later call does nothing.</summary>
    public void MarkFailed() => ready.TrySetResult(false);
}