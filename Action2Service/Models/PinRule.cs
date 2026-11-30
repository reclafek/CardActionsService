namespace Action2Service.Models;

public record PinRule(
    ActionAvailability WhenPinSet,
    ActionAvailability WhenPinNotSet
);