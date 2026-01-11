using EGMCore.Domain;

namespace EGMCoreTests.Domain
{
    public class StateMachineTests
    {
        [Fact]
        public void Invalid_Transition_Is_Blocked()
        {
            // Arrange
            var sm = new StateMachine();

            // Act
            sm.TryTransition(MachineState.RUNNING, "Start");
            var result = sm.TryTransition(MachineState.UPDATING, "Illegal");

            // Assert
            Assert.False(result);
            Assert.Equal(MachineState.RUNNING, sm.CurrentState);
        }
    }
}
