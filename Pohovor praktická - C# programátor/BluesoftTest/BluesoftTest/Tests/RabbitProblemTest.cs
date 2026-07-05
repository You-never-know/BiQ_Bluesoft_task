using System;
using System.Collections.Generic;

namespace BluesoftTest.Tests
{
    class RabbitProblemTest
    {
        public int FemaleStartCount { get; set; }

        public int MaleStartCount { get; set; }

        public long PopulationTarget { get; set; }

        public int CorrectAnswer { get; set; }

        public RabbitProblemTest(int males, int females, long target, int correctAnswer)
        {
            FemaleStartCount = females;
            MaleStartCount = males;
            PopulationTarget = target;
            CorrectAnswer = correctAnswer;
        }

        public bool IsOk(int response)
        {
            return CorrectAnswer == response;
        }

        public static void Test()
        {
            List<RabbitProblemTest> tests = new List<RabbitProblemTest>();
            tests.Add(new RabbitProblemTest(2, 2, 1_000, 10));
            tests.Add(new RabbitProblemTest(2, 2, 1_000_000, 23));
            tests.Add(new RabbitProblemTest(2, 2, 1_000_000_000, 35));
            tests.Add(new RabbitProblemTest(2, 2, 8_000_000_000, 39));
            tests.Add(new RabbitProblemTest(15, 15, 10_000_000_000, 36));
            tests.Add(new RabbitProblemTest(100, 100, 10_000_000_000, 32));
            tests.Add(new RabbitProblemTest(1, 1, 100_000_000_000_000_000, 69));


            tests.ForEach(test =>
            {
                var problem = new RabbitProblem(test.MaleStartCount, test.FemaleStartCount, test.PopulationTarget);
                int response = problem.Run();
                Console.WriteLine($"{test.PopulationTarget:N0} králíků bude {(test.MaleStartCount > 1 ? "ze" : "z")} {test.MaleStartCount} {(test.MaleStartCount > 1 ? "samců" : "samce")} a {test.FemaleStartCount} {(test.FemaleStartCount > 1 ? "samic" : "samice")} za {response} měsíců - {(test.IsOk(response) ? "správně" : "špatně (správně je: " + test.CorrectAnswer + ")")}");
            });
        }
    }
}
