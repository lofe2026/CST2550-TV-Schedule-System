using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TvSchedulerApp.Models;
using TvSchedulerApp.Services;

namespace TvSchedulerTests
{
    [TestClass]
    public class SchedulerServiceTests
    {
        [TestMethod]
        public void AddAndGetById_Works()
        {
            var s = new SchedulerService();
            var p = new TvProgram(
                1, "Movie", "HBO",
                new DateTime(2026, 1, 1, 20, 0, 0),
                new DateTime(2026, 1, 1, 22, 0, 0),
                "Film", "");

            s.AddProgram(p, allowReplace: false);

            Assert.IsTrue(s.TryGetById(1, out var found));
            Assert.AreEqual("Movie", found.Title);
        }

        [TestMethod]
        public void OverlappingSameChannel_Throws()
        {
            var s = new SchedulerService();
            var p1 = new TvProgram(
                1, "A", "HBO",
                new DateTime(2026, 1, 1, 20, 0, 0),
                new DateTime(2026, 1, 1, 21, 0, 0),
                "", "");

            var p2 = new TvProgram(
                2, "B", "HBO",
                new DateTime(2026, 1, 1, 20, 30, 0),
                new DateTime(2026, 1, 1, 21, 30, 0),
                "", "");

            s.AddProgram(p1, allowReplace: false);

            try
            {
                s.AddProgram(p2, allowReplace: false);
                Assert.Fail("Expected conflict exception.");
            }
            catch (InvalidOperationException)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void RemoveProgram_Works()
        {
            var s = new SchedulerService();
            var p = new TvProgram(
                1, "Test", "MBC",
                new DateTime(2026, 1, 2, 10, 0, 0),
                new DateTime(2026, 1, 2, 11, 0, 0),
                "", "");

            s.AddProgram(p, allowReplace: false);
            Assert.IsTrue(s.RemoveProgram(1));
            Assert.IsFalse(s.TryGetById(1, out _));
        }
    }
}
