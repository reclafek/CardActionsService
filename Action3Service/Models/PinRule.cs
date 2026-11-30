namespace Action3Service.Models;

public record PinRule(
    ActionAvailability WhenPinSet,
    ActionAvailability WhenPinNotSet
);