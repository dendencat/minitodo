using System;
using System.Collections.Generic;

namespace TodoStreakCli
{
    public class StreakService
    {
        private readonly TodoData _data;

        public StreakService(TodoData data)
        {
            _data = data;
        }

        public void ProcessStartup()
        {
            var today = DateTime.Today;

            if (_data.LastLoginDate == null)
            {
                // First time ever
                _data.LastLoginDate = today;
                return;
            }

            var lastLogin = _data.LastLoginDate.Value.Date;
            if (lastLogin >= today)
            {
                // Already logged in today or time traveler.
                // Do nothing regarding streak loss.
                _data.LastLoginDate = today;
                return;
            }

            // Calculate missed days.
            // If last login was yesterday (Day X), and today is Day X+1, no missed days *yet*?
            // Actually, streak is about *completing* a task.
            // If I completed a task yesterday, my streak is safe for today until midnight.
            // BUT, if I didn't complete a task yesterday, the streak logic needs to check that.

            // Wait, simply "logging in" doesn't maintain the streak, "completing a task" does.
            // However, the requirements say: "If task is not done, streak breaks. But if freeze exists, consume it."
            // This check usually happens when we transition from one day to the next.
            // If I login today (Day T), and the last time I touched the app was Day L.
            // Check days between L and T.

            // Refined Logic:
            // We need to know the date of the LAST COMPLETED TASK (or last streak update).
            // Actually, we can check `LastStreakUpdateDate`.
            // If `LastStreakUpdateDate` was Yesterday, we are fine. We have today to complete a task.
            // If `LastStreakUpdateDate` was 2 days ago (e.g. Last = 1st, Today = 3rd), we missed the 2nd.
            // Missed Days = (Today - LastStreakUpdateDate).Days - 1.

            // However, if we never updated streak (Streak 0), nothing to lose.
            if (_data.CurrentStreak == 0)
            {
                _data.LastLoginDate = today;
                return;
            }

            DateTime lastUpdate = _data.LastStreakUpdateDate ?? lastLogin; // Fallback if null, though shouldn't be null if streak > 0

            int daysSinceLastUpdate = (today - lastUpdate.Date).Days;

            // Case 1: Updated Yesterday (diff=1). Today is the new day. No missed days yet.
            // Case 2: Updated Today (diff=0). All good.
            // Case 3: Updated 2 days ago (diff=2). Missed 1 day (Yesterday).

            int missedDays = daysSinceLastUpdate - 1;

            if (missedDays > 0)
            {
                // Try to cover with freezes
                if (_data.FreezeCount >= missedDays)
                {
                    _data.FreezeCount -= missedDays;
                    Console.WriteLine($"[情報] {missedDays}日分のタスク未消化がありました。フリーズを{missedDays}つ消費してStreakを維持しました。(残りフリーズ: {_data.FreezeCount})");

                    // Streak is maintained.
                    // Important: "Maintained" means we pretend we did it? Or just don't reset?
                    // "Maintenance" usually means we don't reset to 0.
                    // We treat the missed days as "frozen".
                    // Do we update LastStreakUpdateDate?
                    // If we don't update it, next time we login, it will calculate days again and might charge us again?
                    // YES. We need to effectively "bridge" the gap.
                    // So we set LastStreakUpdateDate to Yesterday (relative to today) so that today becomes the next actionable day?
                    // Or we just update LastStreakUpdateDate to `today.AddDays(-1)`?

                    // User said: "If I login after 2 days gap (missing 2 days), consume 2 freezes."
                    // This implies the gap is filled.
                    // So we should advance the LastStreakUpdateDate to `today - 1 day`, so user has to do today's task.

                    _data.LastStreakUpdateDate = today.AddDays(-1);
                }
                else
                {
                    // Not enough freezes
                    // User said: "At the point when freezes are used up AND streak is broken, freeze record is reset"
                    // And "Streak resets"

                    // Example: Missed 5 days. Have 2 freezes.
                    // Consumes 2 freezes? Or consumes none because not enough?
                    // Usually "consume what you have then die" or "die immediately".
                    // "フリーズを使い切り、かつ連続記録が切れた時点で" -> "When freezes are used up AND streak broken"
                    // Suggests they are consumed first.

                    int freezesToUse = _data.FreezeCount;
                    _data.FreezeCount = 0;
                    _data.CurrentStreak = 0;
                    _data.AchievedMilestones.Clear();

                    Console.WriteLine($"[残念] {missedDays}日分の未消化があり、フリーズが不足したためStreakがリセットされました。(消費フリーズ: {freezesToUse})");

                    // Since streak is 0, LastStreakUpdateDate is irrelevant/reset.
                    _data.LastStreakUpdateDate = null;
                }
            }

            _data.LastLoginDate = today;
        }

        public void CompleteTask()
        {
            var today = DateTime.Today;

            // Check if already updated streak today
            if (_data.LastStreakUpdateDate.HasValue && _data.LastStreakUpdateDate.Value.Date == today)
            {
                Console.WriteLine("[情報] 本日のStreakは既に更新済みです。");
                return;
            }

            _data.CurrentStreak++;
            _data.LastStreakUpdateDate = today;
            Console.WriteLine($"[達成] Streak更新！ 現在のStreak: {_data.CurrentStreak}日");

            CheckMilestones();
        }

        private void CheckMilestones()
        {
            int s = _data.CurrentStreak;

            // Milestones: 3, 7, 14
            List<int> milestones = new List<int> { 3, 7, 14 };

            foreach (var m in milestones)
            {
                if (s >= m && !_data.AchievedMilestones.Contains(m))
                {
                    if (_data.FreezeCount < 3)
                    {
                        _data.FreezeCount++;
                        _data.AchievedMilestones.Add(m);
                        Console.WriteLine($"[ボーナス] {m}日連続達成！ フリーズを獲得しました！ (現在: {_data.FreezeCount}個)");
                    }
                    else
                    {
                        // Milestone reached but freeze full.
                        // Still mark as achieved so we don't spam.
                        _data.AchievedMilestones.Add(m);
                        Console.WriteLine($"[ボーナス] {m}日連続達成！ (フリーズは最大数のため獲得できませんでした)");
                    }
                }
            }
        }
    }
}
