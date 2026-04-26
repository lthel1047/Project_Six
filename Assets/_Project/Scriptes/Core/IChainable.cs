namespace ProjectSix.Core
{

/// <summary>
/// Implemented by PlayerCombo (and future echo-synced entities).
/// Decouples the 3-second soul chain logic from the player MonoBehaviour
/// so EchoSyncSystem can substitute a different IChainable during Sync.
/// </summary>
public interface IChainable
{
    int   ChainCount    { get; }
    float ChainTimer    { get; }
    bool  IsChainActive { get; }

    /// <summary>Reset the 3-second timer and increment chain count.</summary>
    void AcquireChain();

    /// <summary>Reduce chain count by 1 (boss hit). Expires at 0.</summary>
    void DecrementChain();

    /// <summary>Force-expire the chain immediately (e.g., floor transition hazard).</summary>
    void ForceExpire();

    /// <summary>Fired the moment ChainTimer hits 0 — hook for the final burst.</summary>
    event System.Action OnChainExpired;

    /// <summary>Fired on every AcquireChain/DecrementChain. Arg = new count.</summary>
    event System.Action<int> OnChainCountChanged;
}

} // namespace ProjectSix.Core
