using System;
using System.Collections.Generic;

namespace TodoStreak.Core;

public class TodoData
{
    public List<string> Tasks { get; set; } = new();
    public int CurrentStreak { get; set; }
    public int FreezeCount { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public DateTime? LastStreakUpdateDate { get; set; }
    public List<int> AchievedMilestones { get; set; } = new();
}
