using RouteForge.Core.Models;

namespace RouteForge.Core.Services;

public static class GeneticOperators
{
    public static int[] GenerateRandomChromosome(int n, Random rng)
    {
        int[] chromosome = new int[n - 1];

        for (int i = 0; i < chromosome.Length; i++)
        {
            chromosome[i] = i + 1;
        }

        for (int i = chromosome.Length - 1; i > 0; i--)
        {
            var j = rng.Next(0, i + 1);
            (chromosome[i], chromosome[j]) = (chromosome[j], chromosome[i]);
        }

        return chromosome;
    }
    
    public static double EvaluateFitness(int[] chromosome, ProblemInstance problem)
    {
        var routes = GeoHelper.DecodeRoutes(chromosome, problem);

        double totalDistance = 0.0;
        
        foreach (var route in routes)
        {
            totalDistance += problem.DistanceMatrix[0, route[0]];

            for (int i = 0; i < route.Count - 1; i++)
            {
                totalDistance += problem.DistanceMatrix[route[i], route[i + 1]];
            }

            totalDistance += problem.DistanceMatrix[route[^1], 0];
        }

        return totalDistance;
    }

    public static List<int[]> InitializePopulation(int populationSize, int n, Random rng)
    {
        var population = new List<int[]>(populationSize);

        for (int i = 0; i < populationSize; i++)
        {
            population.Add(GeneticOperators.GenerateRandomChromosome(n, rng));
        }

        return population;
    }
    
    public static int[] TournamentSelection(List<int[]> population, List<double> fitnesses, int tournamentSize, Random rng)
    {
        var bestIndex = rng.Next(population.Count);

        for (int i = 0; i < tournamentSize - 1; i++)
        {
            var candidateIndex = rng.Next(population.Count);

            if (fitnesses[candidateIndex] < fitnesses[bestIndex])
            {
                bestIndex = candidateIndex;
            }
        }
        return population[bestIndex];
    }

    public static int[] OrderCrossover(int[] parent1, int[] parent2, Random rng)
    {
        int n = parent1.Length;
        int[] child = new int[n];
        bool[] used = new bool[n + 1];

        var a = rng.Next(n);
        var b = rng.Next(n);

        var start = Math.Min(a, b);
        var end = Math.Max(a, b);
        
        for (int i = start; i <= end; i++)
        {
            child[i] = parent1[i];
            used[parent1[i]] = true;
        }
        
        int childPos = (end + 1) % n;
        
        for (int i = 0; i < n; i++)
        {
            int gene = parent2[(end + 1 + i) % n];

            if (!used[gene])
            {
                child[childPos] = gene;
                used[gene] = true;
                childPos = (childPos + 1) % n;
            }
        }

        return child;
    }

    public static void MutateInversion(int[] chromosome, double mutationRate, Random rng)
    {
        if (rng.NextDouble() >= mutationRate)
            return;

        int a = rng.Next(chromosome.Length);
        int b = rng.Next(chromosome.Length);
        int start = Math.Min(a, b);
        int end = Math.Max(a, b);

        if (start < end)
        {
            Array.Reverse(chromosome, start, end - start + 1);
        }
    }
}