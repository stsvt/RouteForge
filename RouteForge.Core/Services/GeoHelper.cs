using RouteForge.Core.Models;

namespace RouteForge.Core.Services;

public static class GeoHelper
{
    public static double[,] BuildDistanceMatrix(List<PostOffice> offices)
    {
        var n = offices.Count;
        double[,] matrix = new double[n, n];

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = i + 1; j < n ; j++)
            {
                var d = CalculateHaversineDistance(offices[i], offices[j]);

                matrix[i, j] = d;
                matrix[j, i] = d;
            }
        }

        return matrix;
    }

    private static double CalculateHaversineDistance(PostOffice from, PostOffice to)
    {
        var lat1 = from.Lat.ToRadians();
        var lat2 = to.Lat.ToRadians();
        var lon1 = from.Lon.ToRadians();
        var lon2 = to.Lon.ToRadians();
        
        var deltaLat = lat2 - lat1;
        var deltaLon = lon2 - lon1;

        const double R = 6371.0;

        var sinHalfLat = Math.Sin(deltaLat / 2.0);
        var sinHalfLon = Math.Sin(deltaLon / 2.0);
        
        var a = sinHalfLat * sinHalfLat +
                Math.Cos(lat1) * Math.Cos(lat2) * sinHalfLon * sinHalfLon;
        
        a = Math.Clamp(a, 0.0, 1.0);
        
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    public static List<List<int>> DecodeRoutes(int[] chromosome, ProblemInstance problem)
    {
        var routes = new List<List<int>>();
        var currentRoute = new List<int>();
        var currentLoad = 0.0;

        foreach(var officeId in chromosome)
        {
            var demand = problem.Offices[officeId].Demand;

            if (currentLoad + demand > problem.VehicleCapacity && currentRoute.Count > 0)
            {
                routes.Add(currentRoute);
                currentRoute = new List<int>();
                currentLoad = 0.0;
            }
            
            currentRoute.Add(officeId);
            currentLoad += demand;
        }

        if (currentRoute.Count > 0)
        {
            routes.Add(currentRoute);
        }

        return routes;
    }
}