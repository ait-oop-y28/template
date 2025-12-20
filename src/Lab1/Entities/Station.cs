using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class Station : IRouteSection
{
    public Station(double speedLimit, double passengerBoardingTime)
    {
        SpeedLimit = speedLimit >= 0 ? speedLimit : throw new ArgumentException("Speed limit cannot be negative.", nameof(speedLimit));
        PassengerBoardingTime = passengerBoardingTime >= 0 ? passengerBoardingTime : throw new ArgumentException("Time cannot be negative.", nameof(passengerBoardingTime));
    }

    public double SpeedLimit { get; }
    public double PassengerBoardingTime { get; }

    public PassageResult Pass(Train train)
    {
        ArgumentNullException.ThrowIfNull(train);

        if (train.Speed > SpeedLimit)
        {
            return new FailurePassage();
        }

        // The problem states the station stops the train and accelerates it back to arrival speed.
        // The time for this is not specified, only the passenger time.
        // So we only add the passenger time.
        return new SuccessPassage(PassengerBoardingTime);
    }
}
