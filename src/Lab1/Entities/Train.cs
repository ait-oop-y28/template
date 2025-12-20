using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class Train
{
    private readonly double _mass;
    private readonly double _maxForce;
    private readonly double _precision;

    public Train(double mass, double maxForce, double precision)
    {
        _mass = mass > 0 ? mass : throw new ArgumentException("Mass must be positive.", nameof(mass));
        _maxForce = maxForce >= 0 ? maxForce : throw new ArgumentException("Max force cannot be negative.", nameof(maxForce));
        _precision = precision > 0 ? precision : throw new ArgumentException("Precision must be positive.", nameof(precision));
        Speed = 0;
        Acceleration = 0;
    }

    public double Speed { get; private set; }
    public double Acceleration { get; private set; }

    public bool ApplyForce(double force)
    {
        if (force > _maxForce)
        {
            return false;
        }

        Acceleration = force / _mass;
        return true;
    }

    public void ResetAcceleration()
    {
        Acceleration = 0;
    }

    public PassageResult CalculateTime(double distance)
    {
        if (Speed <= 0 && Acceleration <= 0)
        {
            return new TrainCrash();
        }

        double totalTime = 0;
        double remainingDistance = distance;

        while (remainingDistance > 0)
        {
            double resultingSpeed = Speed + (Acceleration * _precision);
            if (resultingSpeed < 0)
            {
                return new TrainCrash();
            }

            double distanceCovered = resultingSpeed * _precision;
            remainingDistance -= distanceCovered;
            Speed = resultingSpeed;
            totalTime += _precision;
        }

        return new SuccessPassage(totalTime);
    }
}
