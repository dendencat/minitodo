using System;
using System.Collections.Generic;

namespace TodoStreak.Core;

public class StreakService
{
    private static readonly int[] Milestones = [3, 7, 14];
    private readonly TodoData _data;

    public StreakService(TodoData data)
    {
        _data = data;
    }

    public TodoOperationResult ProcessStartup()
    {
        var messages = new List<string>();
        var today = DateTime.Today;

        if (_data.LastLoginDate == null)
        {
            _data.LastLoginDate = today;
            return TodoOperationResult.Ok();
        }

        var lastLogin = _data.LastLoginDate.Value.Date;
        if (lastLogin >= today)
        {
            _data.LastLoginDate = today;
            return TodoOperationResult.Ok();
        }

        if (_data.CurrentStreak == 0)
        {
            _data.LastLoginDate = today;
            return TodoOperationResult.Ok();
        }

        var lastUpdate = (_data.LastStreakUpdateDate ?? lastLogin).Date;
        var missedDays = (today - lastUpdate).Days - 1;

        if (missedDays > 0)
        {
            if (_data.FreezeCount >= missedDays)
            {
                _data.FreezeCount -= missedDays;
                _data.LastStreakUpdateDate = today.AddDays(-1);
                messages.Add($"{missedDays}日分の未完了をFreezeで保護しました。残りFreeze: {_data.FreezeCount}");
            }
            else
            {
                var usedFreezes = _data.FreezeCount;
                _data.FreezeCount = 0;
                _data.CurrentStreak = 0;
                _data.AchievedMilestones.Clear();
                _data.LastStreakUpdateDate = null;
                messages.Add($"{missedDays}日分の未完了があり、Freezeが不足したためStreakをリセットしました。消費Freeze: {usedFreezes}");
            }
        }

        _data.LastLoginDate = today;
        return TodoOperationResult.Ok(messages);
    }

    public TodoOperationResult CompleteTask()
    {
        var messages = new List<string>();
        var today = DateTime.Today;

        if (_data.LastStreakUpdateDate.HasValue && _data.LastStreakUpdateDate.Value.Date == today)
        {
            return TodoOperationResult.Ok("本日のStreakはすでに更新済みです。");
        }

        _data.CurrentStreak++;
        _data.LastStreakUpdateDate = today;
        messages.Add($"Streakを更新しました。現在 {_data.CurrentStreak}日連続です。");
        messages.AddRange(CheckMilestones());

        return TodoOperationResult.Ok(messages);
    }

    private IEnumerable<string> CheckMilestones()
    {
        foreach (var milestone in Milestones)
        {
            if (_data.CurrentStreak < milestone || _data.AchievedMilestones.Contains(milestone))
            {
                continue;
            }

            _data.AchievedMilestones.Add(milestone);

            if (_data.FreezeCount < 3)
            {
                _data.FreezeCount++;
                yield return $"{milestone}日連続を達成しました。Freezeを1個獲得しました。";
            }
            else
            {
                yield return $"{milestone}日連続を達成しました。Freezeは上限のため増えません。";
            }
        }
    }
}
