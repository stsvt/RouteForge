namespace RouteForge.Core.Models;

public record ProblemInstance
{
    public List<PostOffice> Offices { get; init; }
    public double[,] DistanceMatrix { get; init; }
    public double VehicleCapacity { get; init; }
}