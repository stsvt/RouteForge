using RouteForge.Core.Models;
using RouteForge.Core.Services;

namespace RouteForge.Core;

public class Program
{
    public static void Main()
    {
        string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "export.json");

        var elements = DataLoader.LoadElements(filePath);

        if (elements.Count == 0)
            return;
        
        var rng = new Random(42);

        var novaPoshta = DataLoader.ExtractLocations(elements, rng, "Нова пошта", "Nova Poshta");
        var ukrPoshta = DataLoader.ExtractLocations(elements, rng, "Укрпошта", "Ukrposhta");

        Console.WriteLine($"Нова пошта: {novaPoshta.Count} відділень");
        Console.WriteLine($"Укрпошта: {ukrPoshta.Count} відділень");

        foreach (var office in novaPoshta.Take(2))
        {
            Console.WriteLine(
                $"[{office.OsmId}] {office.Name} -> ({office.Lat}, {office.Lon}) | Demand: {office.Demand}");
        }

        var n = novaPoshta.Count;
        var novaPoshtaOffices = novaPoshta.Take(n).ToList();
        var distancesMatrix = GeoHelper.BuildDistanceMatrix(novaPoshtaOffices);
        
        var problem = new ProblemInstance
        {
            Offices = novaPoshtaOffices,
            DistanceMatrix = distancesMatrix,
            VehicleCapacity = 80
        };
        
        int populationSize = 100;
        int generations = 500;
        int tournamentSize = 4;
        double mutationRate = 0.15;
        
        var population = GeneticOperators.InitializePopulation(populationSize, n, rng);
        
        int[]? bestChromosome = null;
        double bestDistance = double.MaxValue;

        for (int gen = 0; gen < generations; gen++)
        {
            var fitnesses = population
                .Select(c => GeneticOperators.EvaluateFitness(c, problem))
                .ToList();

            int bestIdx = 0;
            for (int i = 1; i < fitnesses.Count; i++)
            {
                if (fitnesses[i] < fitnesses[bestIdx])
                    bestIdx = i;
            }

            if (fitnesses[bestIdx] < bestDistance)
            {
                bestDistance = fitnesses[bestIdx];
                bestChromosome = (int[])population[bestIdx].Clone();
            }

            var newPopulation = new List<int[]>(populationSize)
            {
                (int[])population[bestIdx].Clone()
            };

            while (newPopulation.Count < populationSize)
            {
                var parent1 = GeneticOperators.TournamentSelection(population, fitnesses, tournamentSize, rng);
                var parent2 = GeneticOperators.TournamentSelection(population, fitnesses, tournamentSize, rng);

                var child = GeneticOperators.OrderCrossover(parent1, parent2, rng);
                GeneticOperators.MutateInversion(child, mutationRate, rng);

                newPopulation.Add(child);
            }

            population = newPopulation;

            if (gen % 50 == 0 || gen == generations - 1)
            {
                Console.WriteLine($"Покоління {gen,3}: {bestDistance:F2} км");
            }
        }
        
        Console.WriteLine($"\nНайкращий знайдений маршрут: {bestDistance:F2} км");
        var bestRoutes = GeoHelper.DecodeRoutes(bestChromosome!, problem);
        Console.WriteLine($"Кількість машин: {bestRoutes.Count}");
        
        string outputPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "routes.geojson");
        GeoJsonExporter.SaveRoutes(bestRoutes, problem, outputPath);
        Console.WriteLine($"GeoJSON збережено у: {outputPath}");

    }
}