using System;
using System.Collections.Generic;

/// <summary>
/// A lightweight, code-driven finite state machine keyed by a label type (typically an enum).
/// Each state can define optional enter, update, and exit callbacks.
/// </summary>
/// <typeparam name="TLabel">The type used to identify states (typically an enum).</typeparam>
/// <remarks>
/// <para>
/// State machines keep behavior organized when an object moves between distinct modes:
/// <list type="bullet">
/// <item><description>Enemy AI (idle, patrol, chase, attack)</description></item>
/// <item><description>Game flow (menu, playing, paused, game over)</description></item>
/// <item><description>Character control (grounded, jumping, falling)</description></item>
/// </list>
/// </para>
/// <para>
/// Register states with <see cref="AddState"/>, activate one with <see cref="ChangeState"/>,
/// and call <see cref="Update"/> every frame to run the active state's update callback.
/// See <see cref="StateMachineExample"/> for a complete MonoBehaviour usage example.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// enum DoorState { Open, Closed }
///
/// StateMachine&lt;DoorState&gt; door = new();
/// door.AddState(DoorState.Open, onEnter: () => Debug.Log("Door opened"));
/// door.AddState(DoorState.Closed, onEnter: () => Debug.Log("Door closed"));
///
/// door.ChangeState(DoorState.Closed);
/// door.CurrentState = DoorState.Open; // equivalent to ChangeState
/// </code>
/// </example>
public class StateMachine<TLabel>
{
    State<TLabel> currentState;
    readonly Dictionary<TLabel, State<TLabel>> states = new();

    /// <summary>
    /// Gets the label of the currently active state, or sets it to transition to another state.
    /// Setting this property is equivalent to calling <see cref="ChangeState"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when getting the value while no state is active.</exception>
    /// <exception cref="ArgumentException">Thrown when setting a label that has not been registered.</exception>
    public TLabel CurrentState
    {
        get => currentState != null
            ? currentState.Label
            : throw new InvalidOperationException("State machine has no active state.");
        set => ChangeState(value);
    }

    /// <summary>
    /// True while the machine has an active state; false before the first
    /// <see cref="ChangeState"/> call or after <see cref="Exit"/>.
    /// </summary>
    public bool HasState => currentState != null;

    /// <summary>
    /// Transitions to the given state: invokes the current state's exit callback (if any),
    /// then the new state's enter callback (if any).
    /// </summary>
    /// <param name="newState">The label of the state to activate. Must have been registered with <see cref="AddState"/>.</param>
    /// <exception cref="ArgumentException">Thrown when the label has not been registered.</exception>
    public void ChangeState(TLabel newState)
    {
        if (!states.TryGetValue(newState, out var nextState))
            throw new ArgumentException($"State '{newState}' not registered in state machine.");

        currentState?.OnExit?.Invoke();
        currentState = nextState;
        currentState.OnEnter?.Invoke();
    }

    /// <summary>
    /// Registers a new state with its optional lifecycle callbacks.
    /// Registering does not activate the state; call <see cref="ChangeState"/> for that.
    /// </summary>
    /// <param name="newState">The label identifying the state.</param>
    /// <param name="onEnter">Called once when the state becomes active, or null.</param>
    /// <param name="onUpdate">Called on every <see cref="Update"/> while the state is active, or null.</param>
    /// <param name="onExit">Called once when the state is left, or null.</param>
    /// <exception cref="ArgumentException">Thrown when the label is already registered.</exception>
    public void AddState(TLabel newState, Action onEnter = null, Action onUpdate = null, Action onExit = null)
    {
        if (!states.TryAdd(newState, new State<TLabel>(newState, onEnter, onUpdate, onExit)))
            throw new ArgumentException($"State '{newState}' already registered.");
    }

    /// <summary>
    /// Invokes the active state's update callback. Call this every frame
    /// (e.g., from a MonoBehaviour's Update). Does nothing if no state is active.
    /// </summary>
    public void Update()
    {
        currentState?.OnUpdate?.Invoke();
    }

    /// <summary>
    /// Invokes the active state's exit callback and leaves the machine with no active state.
    /// Useful for cleanup, e.g., when the owning object is disabled or destroyed.
    /// </summary>
    public void Exit()
    {
        currentState?.OnExit?.Invoke();
        currentState = null;
    }
}
