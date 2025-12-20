using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class ForceTrack : IRouteSection
{
    public ForceTrack(double length, double force)
    {
        Length = length > 0 ? length : throw new ArgumentException("Length must be positive.", nameof(length));
        Force = force;
    }

    public double Length { get; }
    public double Force { get; }

    public PassageResult Pass(Train train)
    {
        ArgumentNullException.ThrowIfNull(train);

        if (!train.ApplyForce(Force))
        {
            return new TrainCrash();
        }

        PassageResult result = train.CalculateTime(Length);

        train.ResetAcceleration();

        return result;
    }
}
