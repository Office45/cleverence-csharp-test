namespace Cleverence.TestTask.Core;

/// <summary>
/// Задача 2. A static "server" holding an <see cref="int"/> counter that is
/// read by many clients concurrently and written by a few.
///
/// Concurrency contract required by the task:
///   * readers may read in parallel without blocking each other;
///   * writers run strictly one at a time, never simultaneously;
///   * while a writer is updating the value, readers wait for it to finish.
///
/// These are exactly the guarantees of a reader/writer lock, so the class is
/// built around <see cref="ReaderWriterLockSlim"/>.
///
/// Note: for a single <see cref="int"/> a lock-free pair of
/// <see cref="Interlocked.Add(ref int,int)"/> + <see cref="Volatile.Read(ref int)"/>
/// would be faster. The reader/writer lock is used here deliberately because
/// (a) it matches the semantics spelled out in the task and (b) it keeps the
/// design correct if the protected state later grows beyond one atomic field.
/// </summary>
public static class Counter
{
    private static readonly ReaderWriterLockSlim Gate = new(LockRecursionPolicy.NoRecursion);
    private static int _count;

    /// <summary>Reads the current value. Multiple readers proceed in parallel.</summary>
    public static int GetCount()
    {
        Gate.EnterReadLock();
        try
        {
            return _count;
        }
        finally
        {
            Gate.ExitReadLock();
        }
    }

    /// <summary>Atomically adds <paramref name="value"/> to the counter under an exclusive write lock.</summary>
    public static void AddToCount(int value)
    {
        Gate.EnterWriteLock();
        try
        {
            _count += value;
        }
        finally
        {
            Gate.ExitWriteLock();
        }
    }

    /// <summary>Resets the counter to zero. Exposed mainly so tests start from a known state.</summary>
    public static void Reset()
    {
        Gate.EnterWriteLock();
        try
        {
            _count = 0;
        }
        finally
        {
            Gate.ExitWriteLock();
        }
    }
}
