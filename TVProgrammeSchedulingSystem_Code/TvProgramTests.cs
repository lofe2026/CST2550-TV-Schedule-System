using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TvSchedulerApp.Models;

namespace TvSchedulerTests
{
    [TestClass]
    public class TvProgramTests
    {
        [TestMethod]
        public void CreateProgram_Valid_Works()
        {
            var p = new TvProgram(
                1, "News", "MBC",
                new DateTime(2026, 1, 1, 19, 0, 0),
                new DateTime(2026, 1, 1, 19, 30, 0),
                "News", "Daily news");

            Assert.AreEqual(1, p.ProgramId);
            Assert.AreEqual("News", p.Title);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreateProgram_EndBeforeStart_Throws()
        {
            var now = new DateTime(2026, 1, 1, 10, 0, 0);
            _ = new TvProgram(1, "Bad", "MBC", now, now.AddMinutes(-10), "", "");
        }
    }
}
