using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class Route
{
    private readonly IReadOnlyCollection<IRouteSection> _sections;
    private readonly double _endOfRouteSpeedLimit;

    public Route(IEnumerable<IRouteSection> sections, double endOfRouteSpeedLimit)
    {
        ArgumentNullException.ThrowIfNull(sections);
        _sections = sections.ToList();
        _endOfRouteSpeedLimit = endOfRouteSpeedLimit >= 0 ? endOfRouteSpeedLimit : throw new ArgumentException("Speed limit cannot be negative.", nameof(endOfRouteSpeedLimit));
    }

    public PassageResult Pass(Train train)
    {
        ArgumentNullException.ThrowIfNull(train);

        double totalTime = 0;

        foreach (IRouteSection section in _sections)
        {
            PassageResult result = section.Pass(train);
            switch (result)
            {
                case SuccessPassage success:
                    totalTime += success.Time;
                    break;
                case FailurePassage or TrainCrash:
                    return result; // Propagate failure up
                default:
                    // Should not happen with a sealed hierarchy
                    return new FailurePassage();
            }
        }

        return train.Speed > _endOfRouteSpeedLimit ? new FailurePassage() : new SuccessPassage(totalTime);
    }
}
