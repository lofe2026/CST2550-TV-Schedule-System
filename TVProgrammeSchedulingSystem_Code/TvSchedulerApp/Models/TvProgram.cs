using System;

namespace TvSchedulerApp.Models
{
    public class TvProgram
    {
        public int ProgramId { get; }
        public string Title { get; }
        public string Channel { get; }
        public DateTime StartTime { get; }
        public DateTime EndTime { get; }
        public string Genre { get; }
        public string Description { get; }

        public TvProgram(int programId, string title, string channel, DateTime start, DateTime end, string genre, string description)
        {
            if (programId <= 0) throw new ArgumentException("ProgramId must be > 0");
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required");
            if (string.IsNullOrWhiteSpace(channel)) throw new ArgumentException("Channel is required");
            if (end <= start) throw new ArgumentException("EndTime must be after StartTime");

            ProgramId = programId;
            Title = title.Trim();
            Channel = channel.Trim();
            StartTime = start;
            EndTime = end;
            Genre = (genre ?? "").Trim();
            Description = (description ?? "").Trim();
        }

        public override string ToString()
        {
            return $"{ProgramId} | {Channel} | {StartTime:yyyy-MM-dd HH:mm} - {EndTime:HH:mm} | {Title} [{Genre}]";
        }
    }
}
