using System.Text;
using Microsoft.Extensions.Logging;

namespace AdventOfCode2026;

public class Day2(ILogger<Day2> logger)
{
    private const string waypoints = "roygbv";

    public int SolvePart1(string input)
    {
        var totalDistanceTravelled = 0;
        var currentWaypoint = 'r';

        foreach (var nextWaypoint in input)
        {
            var distanceTravelled = distanceFrom(currentWaypoint, nextWaypoint);
            currentWaypoint = nextWaypoint;
            totalDistanceTravelled += distanceTravelled;

            logger.LogInformation("Robot travels distance {distanceTravelled} to next {nextWaypoint} waypoint",
                distanceTravelled, nextWaypoint);
        }
        return totalDistanceTravelled;
    }

    public int SolvePart2(string input)
    {
        var groupedWaypoints = input.CountBy(c => c).ToDictionary();

        var currentWaypoint = 'r';
        var optimizedWaypoints = new StringBuilder();
        while (groupedWaypoints.Any(waypoint => waypoint.Value > 0))
        {
            var nextWaypoint = groupedWaypoints.Where(waypoint => waypoint.Value > 0)
                .Select(waypoint => new { waypoint.Key, Distance = distanceFrom(currentWaypoint, waypoint.Key) })
                .OrderByDescending(waypoint => waypoint.Distance)
                .First();

            logger.LogInformation("Instruction to add is {nextWaypoint} with distance {distance}", nextWaypoint.Key, nextWaypoint.Distance);
            currentWaypoint = nextWaypoint.Key;
            optimizedWaypoints.Append(nextWaypoint.Key);
            groupedWaypoints[nextWaypoint.Key] -= 1;
            
            
        }

        var optimizedPath = optimizedWaypoints.ToString();

        return SolvePart1(optimizedPath);
    }

    private int distanceFrom(char current, char next)
    {
        var currentIndex = waypoints.IndexOf(current);
        var nextWaypointIndex = waypoints.IndexOf(next);

        if (currentIndex == nextWaypointIndex)
        {
            return waypoints.Length;
        }
        else if (currentIndex < nextWaypointIndex)
        {
            return nextWaypointIndex - currentIndex;
        }
        else
        {
            return waypoints.Length - (currentIndex - nextWaypointIndex);
        }
        
    }
}