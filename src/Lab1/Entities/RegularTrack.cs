using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class RegularTrack : IRouteSection
{
    public RegularTrack(double length)
    {
        Length = length > 0 ? length : throw new ArgumentException("Length must be positive.", nameof(length));
    }

    public double Length { get; }

    public PassageResult Pass(Train train)
    {
        ArgumentNullException.ThrowIfNull(train);

        return train.CalculateTime(Length);
    }
}
