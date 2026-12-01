namespace Packman.Util.Cli.Reference;

public class TestStatistics
{
    public int PackmanBetter { get; set; }
    public int PackmanWorse { get; set; }
    public int PackmanSame { get; set; }
    public int PackmanTotal { get; set; }
    public int LegacyTotal { get; set; }
    public int TimedOut { get; set; }

    // Timing statistics
    public TimeSpan PackmanTotalTime { get; set; }
    public TimeSpan LegacyTotalTime { get; set; }
    public int PackmanFaster { get; set; }
    public int PackmanSlower { get; set; }
    public int PackmanSameSpeed { get; set; }
}
