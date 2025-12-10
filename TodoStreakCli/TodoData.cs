using System;
using System.Collections.Generic;

namespace TodoStreakCli
{
    public class TodoData
    {
        public List<string> Tasks { get; set; } = new List<string>();
        public int CurrentStreak { get; set; } = 0;
        public int FreezeCount { get; set; } = 0;
        public DateTime? LastLoginDate { get; set; }
        public DateTime? LastStreakUpdateDate { get; set; }
        public List<int> AchievedMilestones { get; set; } = new List<int>();
    }
}
