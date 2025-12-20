using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public interface IRouteSection
{
    PassageResult Pass(Train train);
}
