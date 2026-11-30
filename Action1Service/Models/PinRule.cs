namespace Action1Service.Models;

public record PinRule(
    ActionAvailability WhenPinSet,
    ActionAvailability WhenPinNotSet
);