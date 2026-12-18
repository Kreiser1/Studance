namespace Studance.Core.Models;

public sealed class AcademicPerformanceSnapshot
{
    public required int CurrentPoints { get; set; }
    public int CurrentGrade { get; set; }
    
    public int RetakePoints { get; set; }
    public int RetakePointsNew { get; set; }
    
    public int FinalPoints { get; set; }
    public int FinalGrade { get; set; }
    
    public double DisciplinePerformance { get; set; }
    public double StudentAveragePerformance { get; set; }
    
    public int AvailableCheckpointPoints { get; set; }
    public int MaxAvailableCheckpointPoints { get; set; }
}