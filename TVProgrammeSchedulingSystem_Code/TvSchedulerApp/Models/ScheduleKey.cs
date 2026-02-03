using System;

namespace TvSchedulerApp.Models
{
    public struct ScheduleKey : IComparable<ScheduleKey>
    {
        public DateTime StartTime { get; }
        public int ProgramId { get; }

        public ScheduleKey(DateTime startTime, int programId)
        {
            StartTime = startTime;
            ProgramId = programId;
        }

        public int CompareTo(ScheduleKey other)
        {
            int c = StartTime.CompareTo(other.StartTime);
            if (c != 0) return c;
            return ProgramId.CompareTo(other.ProgramId);
        }

        public override string ToString() => $"{StartTime:yyyy-MM-dd HH:mm}#{ProgramId}";
    }
}
