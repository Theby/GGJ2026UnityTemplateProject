using System;

/// <summary>
/// An immutable state definition used by <see cref="StateMachine{TLabel}"/>.
/// Bundles a label with the optional callbacks invoked during the state's lifecycle.
/// </summary>
/// <typeparam name="TLabel">The type used to identify states (typically an enum).</typeparam>
/// <remarks>
/// Instances are created internally by <see cref="StateMachine{TLabel}.AddState"/>;
/// you normally don't need to construct them yourself.
/// </remarks>
public class State<TLabel>
{
    /// <summary>
    /// The identifier of this state within its state machine.
    /// </summary>
    public TLabel Label { get; }

    /// <summary>
    /// Callback invoked once when the state machine transitions into this state. May be null.
    /// </summary>
    public Action OnEnter { get; }

    /// <summary>
    /// Callback invoked every time the state machine is updated while this state is active. May be null.
    /// </summary>
    public Action OnUpdate { get; }

    /// <summary>
    /// Callback invoked once when the state machine transitions out of this state. May be null.
    /// </summary>
    public Action OnExit { get; }

    /// <summary>
    /// Creates a new state definition.
    /// </summary>
    /// <param name="label">The identifier for this state.</param>
    /// <param name="onEnter">Called when the state becomes active, or null for no enter behavior.</param>
    /// <param name="onUpdate">Called on every update while the state is active, or null for no update behavior.</param>
    /// <param name="onExit">Called when the state is left, or null for no exit behavior.</param>
    public State(TLabel label, Action onEnter, Action onUpdate, Action onExit)
    {
        Label = label;
        OnEnter = onEnter;
        OnUpdate = onUpdate;
        OnExit = onExit;
    }
}
