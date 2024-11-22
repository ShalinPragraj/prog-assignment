using Stateless;

namespace TaskOneDraft.StateMachine
{
    public class ClaimStateMachine
    {
        // Enum for the claim states
        public enum ClaimState
        {
            Pending,
            Approved,
            Rejected
        }

        // Enum for the triggers that transition between states
        public enum ClaimTrigger
        {
            Approve,
            Reject,
            Reset // For future use if needed
        }

        private readonly StateMachine<ClaimState, ClaimTrigger> _stateMachine;

        public ClaimState CurrentState { get; private set; }

        public ClaimStateMachine(ClaimState initialState = ClaimState.Pending)
        {
            CurrentState = initialState;

            // Initialize the state machine with the initial state
            _stateMachine = new StateMachine<ClaimState, ClaimTrigger>(() => CurrentState, s => CurrentState = s);

            ConfigureStateMachine();
        }

        private void ConfigureStateMachine()
        {
            // Define transitions from Pending
            _stateMachine.Configure(ClaimState.Pending)
                .Permit(ClaimTrigger.Approve, ClaimState.Approved)
                .Permit(ClaimTrigger.Reject, ClaimState.Rejected);

            // Define Approved state (no transitions for now)
            _stateMachine.Configure(ClaimState.Approved)
                .OnEntry(() => OnApproved())
                .Ignore(ClaimTrigger.Approve); // Ignore further "Approve" triggers

            // Define Rejected state (no transitions for now)
            _stateMachine.Configure(ClaimState.Rejected)
                .OnEntry(() => OnRejected())
                .Ignore(ClaimTrigger.Reject); // Ignore further "Reject" triggers
        }

        public void TriggerApproval()
        {
            _stateMachine.Fire(ClaimTrigger.Approve);
        }

        public void TriggerRejection()
        {
            _stateMachine.Fire(ClaimTrigger.Reject);
        }

        private void OnApproved()
        {
            // Any logic to execute when a claim is approved
            // e.g., notify lecturer, update logs, etc.
        }

        private void OnRejected()
        {
            // Any logic to execute when a claim is rejected
            // e.g., notify lecturer, update logs, etc.
        }
    }
}
