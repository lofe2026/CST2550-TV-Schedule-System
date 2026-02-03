using System;
using TvSchedulerApp.DataStructures;
using TvSchedulerApp.Models;

namespace TvSchedulerApp.Services
{
    public class SchedulerService
    {
        private readonly HashTable<int, TvProgram> _byId = new HashTable<int, TvProgram>();
        private readonly HashTable<string, AvlTree<ScheduleKey, TvProgram>> _byChannel =
            new HashTable<string, AvlTree<ScheduleKey, TvProgram>>();

        // to allow scanning all channel schedules (since HashTable has no iterator)
        private readonly DynamicArray<string> _channelIndex = new DynamicArray<string>();

        private int _maxId = 0;

        public int NextId() => _maxId + 1;

        public void LoadPrograms(DynamicArray<TvProgram> programs)
        {
            for (int i = 0; i < programs.Count; i++)
                AddProgram(programs[i], allowReplace: true);
        }

        public bool TryGetById(int id, out TvProgram p) => _byId.TryGet(id, out p);

        public void AddProgram(TvProgram p, bool allowReplace)
        {
            if (p.ProgramId > _maxId) _maxId = p.ProgramId;

            if (!allowReplace && _byId.TryGet(p.ProgramId, out _))
                throw new InvalidOperationException("ProgramId already exists.");

            EnsureChannelIndexed(p.Channel);

            if (HasOverlap(p.Channel, p.StartTime, p.EndTime, p.ProgramId))
                throw new InvalidOperationException("Schedule conflict on same channel (overlapping time).");

            _byId.Put(p.ProgramId, p);

            if (!_byChannel.TryGet(p.Channel, out var tree))
            {
                tree = new AvlTree<ScheduleKey, TvProgram>();
                _byChannel.Put(p.Channel, tree);
            }

            tree.Insert(new ScheduleKey(p.StartTime, p.ProgramId), p);
        }

        public bool RemoveProgram(int programId)
        {
            if (!_byId.TryGet(programId, out var existing))
                return false;

            _byId.Remove(programId);

            if (_byChannel.TryGet(existing.Channel, out var tree))
                tree.Remove(new ScheduleKey(existing.StartTime, existing.ProgramId));

            return true;
        }

        public DynamicArray<TvProgram> SearchTitleContains(string text)
        {
            text = (text ?? "").Trim().ToLowerInvariant();
            var results = new DynamicArray<TvProgram>();

            ScanAllPrograms(p =>
            {
                if (p.Title.ToLowerInvariant().Contains(text))
                    results.Add(p);
            });

            return results;
        }

        public DynamicArray<TvProgram> GetSchedule(string channel, DateTime day)
        {
            var results = new DynamicArray<TvProgram>();

            if (!_byChannel.TryGet(channel, out var tree))
                return results;

            DateTime startDay = day.Date;
            DateTime endDay = startDay.AddDays(1);

            tree.InOrder((k, v) =>
            {
                if (v.StartTime >= startDay && v.StartTime < endDay)
                    results.Add(v);
            });

            return results;
        }

        public DynamicArray<TvProgram> ExportAll()
        {
            var results = new DynamicArray<TvProgram>();
            ScanAllPrograms(p => results.Add(p));
            return results;
        }

        private void EnsureChannelIndexed(string channel)
        {
            for (int i = 0; i < _channelIndex.Count; i++)
            {
                if (string.Equals(_channelIndex[i], channel, StringComparison.OrdinalIgnoreCase))
                    return;
            }
            _channelIndex.Add(channel);
        }

        private void ScanAllPrograms(Action<TvProgram> visit)
        {
            for (int i = 0; i < _channelIndex.Count; i++)
            {
                string ch = _channelIndex[i];
                if (_byChannel.TryGet(ch, out var tree))
                {
                    tree.InOrder((k, v) => visit(v));
                }
            }
        }

        private bool HasOverlap(string channel, DateTime start, DateTime end, int ignoreId)
        {
            if (!_byChannel.TryGet(channel, out var tree))
                return false;

            bool overlap = false;

            tree.InOrder((k, v) =>
            {
                if (overlap) return;
                if (v.ProgramId == ignoreId) return;

                // overlap condition:
                if (start < v.EndTime && end > v.StartTime)
                    overlap = true;
            });

            return overlap;
        }
    }
}
