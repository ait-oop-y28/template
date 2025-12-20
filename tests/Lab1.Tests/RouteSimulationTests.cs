using Itmo.ObjectOrientedProgramming.Lab1.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class RouteSimulationTests
{
    // Cценарий 1: Успешное прохождение
    [Fact]
    public void Scenario1_SuccessfulPassage()
    {
        // Arrange
        var train = new Train(mass: 100, maxForce: 10000, precision: 1);
        var route = new Route(new IRouteSection[]
        {
            new ForceTrack(length: 1000, force: 5000), // Ускоряемся
            new RegularTrack(length: 5000),
        }, endOfRouteSpeedLimit: 1000);

        // Act
        PassageResult result = route.Pass(train);

        // Assert
        Assert.IsType<SuccessPassage>(result);
    }

    // Cценарий 2: Неудача из-за превышения скорости на маршруте
    [Fact]
    public void Scenario2_FailureDueToRouteSpeedLimitExceeded()
    {
        // Arrange
        var train = new Train(mass: 100, maxForce: 10000, precision: 1);
        var route = new Route(new IRouteSection[]
        {
            new ForceTrack(length: 2000, force: 8000), // Ускоряемся слишком сильно
            new RegularTrack(length: 5000),
        }, endOfRouteSpeedLimit: 200);

        // Act
        PassageResult result = route.Pass(train);

        // Assert
        Assert.IsType<FailurePassage>(result);
    }

    // Cценарий 3: Успешное прохождение со станцией
    [Fact]
    public void Scenario3_SuccessfulPassageWithStation()
    {
        // Arrange
        var train = new Train(mass: 100, maxForce: 10000, precision: 1);
        var route = new Route(new IRouteSection[]
        {
            new ForceTrack(length: 1000, force: 3000), // Ускоряемся
            new RegularTrack(length: 2000),
            new Station(speedLimit: 500, passengerBoardingTime: 100),
            new RegularTrack(length: 2000),
        }, endOfRouteSpeedLimit: 500);

        // Act
        PassageResult result = route.Pass(train);

        // Assert
        Assert.IsType<SuccessPassage>(result);
    }

    // Cценарий 4: Неудача из-за превышения скорости на станции
    [Fact]
    public void Scenario4_FailureDueToStationSpeedLimitExceeded()
    {
        // Arrange
        var train = new Train(mass: 100, maxForce: 10000, precision: 1);
        var route = new Route(new IRouteSection[]
        {
            new ForceTrack(length: 1000, force: 8000), // Слишком быстро для станции
            new Station(speedLimit: 100, passengerBoardingTime: 100),
            new RegularTrack(length: 1000),
        }, endOfRouteSpeedLimit: 500);

        // Act
        PassageResult result = route.Pass(train);

        // Assert
        Assert.IsType<FailurePassage>(result);
    }

    // Cценарий 5: Неудача из-за превышения скорости на маршруте, но не на станции
    [Fact]
    public void Scenario5_FailureDueToRouteSpeedLimitButNotStation()
    {
        // Arrange
        var train = new Train(mass: 100, maxForce: 10000, precision: 1);
        var route = new Route(new IRouteSection[]
        {
            new ForceTrack(length: 1000, force: 6000), // Скорость ок для станции, но не для маршрута
            new RegularTrack(length: 1000),
            new Station(speedLimit: 500, passengerBoardingTime: 100),
            new RegularTrack(length: 5000),
        }, endOfRouteSpeedLimit: 300);

        // Act
        PassageResult result = route.Pass(train);

        // Assert
        Assert.IsType<FailurePassage>(result);
    }

    // Cценарий 6: Сложный успешный маршрут с торможением
    [Fact]
    public void Scenario6_ComplexSuccessfulRouteWithDeceleration()
    {
        // Arrange
        var train = new Train(mass: 100, maxForce: 10000, precision: 1);
        var route = new Route(new IRouteSection[]
        {
            new ForceTrack(length: 1000, force: 8000), // > скорости станции
            new RegularTrack(length: 1000),
            new ForceTrack(length: 500, force: -4000), // тормозим до скорости станции
            new Station(speedLimit: 250, passengerBoardingTime: 100),
            new RegularTrack(length: 1000),
            new ForceTrack(length: 2000, force: 8000), // > скорости маршрута
            new RegularTrack(length: 1000),
            new ForceTrack(length: 1000, force: -4000), // тормозим до скорости маршрута
        }, endOfRouteSpeedLimit: 350);

        // Act
        PassageResult result = route.Pass(train);

        // Assert
        Assert.IsType<SuccessPassage>(result);
    }

    // Cценарий 7: Неудача - поезд не движется
    [Fact]
    public void Scenario7_FailureWhenTrainIsStatic()
    {
        // Arrange
        var train = new Train(mass: 100, maxForce: 10000, precision: 1);
        var route = new Route(new IRouteSection[]
        {
            new RegularTrack(length: 1000), // Нет начальной скорости или ускорения
        }, endOfRouteSpeedLimit: 100);

        // Act
        PassageResult result = route.Pass(train);

        // Assert
        Assert.IsType<TrainCrash>(result);
    }

    // Cценарий 8: Неудача - поезд останавливается и едет назад
    [Fact]
    public void Scenario8_FailureWhenTrainReverses()
    {
        // Arrange
        var train = new Train(mass: 100, maxForce: 10000, precision: 1);
        var route = new Route(new IRouteSection[]
        {
            new ForceTrack(length: 1000, force: 1000),   // Разгон
            new ForceTrack(length: 2000, force: -2000), // Сильное торможение, приводящее к отрицательной скорости
        }, endOfRouteSpeedLimit: 100);

        // Act
        PassageResult result = route.Pass(train);

        // Assert
        Assert.IsType<TrainCrash>(result);
    }
}
