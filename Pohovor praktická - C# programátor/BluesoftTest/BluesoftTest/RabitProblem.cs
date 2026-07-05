using System;
using System.Collections.Generic;
using System.Linq;

namespace BluesoftTest
{
    /// <summary>
    /// Králíci jsou známí pro rychlost s jakou se množí, ale za jak dlouho ovládnou celou planetu ?
    /// Začneš s malou populací králíků a musíš zjistit za jak dlouho jich bude víc, než lidí.
    /// 
    /// Zadání:
    /// Každá plodná samice má každý měsíc 12 mláďat (5 samců a 7 samic) <see cref="MaleOffspring"/> <seealso cref="FemaleOffspring"/>.
    /// Samice začne být plodná ve věku 4 měsíců a je plodná až do smrti <see cref="FemaleMaturityAge"/>.
    /// Králíci umírají ve věku 5 let <see cref="MaxAge"/>.
    /// Počáteční králíciv tvém experimentu jsou staří 2 měsíce <see cref="RabbitStartAge"/>
    /// 
    /// Každý měsíc se stane následující : 
    /// 1) Plodná samice se rozmnoží
    /// 2) Králíci zestárnou o jeden měsíc (kromě nově narozených). Ti kteří dosáhnou daného věku, umírají.
    /// 3) Spočítání populace
    /// Toto pořadí je nuntné dodržet, jinak je možné, že budeš počítat špatně.
    /// 
    /// Jako zadání můžeš dostat např. 2 samce, 2 samice a je třeba aby populace králíků dosáhla 8 miliard.
    /// Tyto hodnoty jsou předány v konstruktoru a ty tedy pracuješ s proměnými.
    /// <see cref="StartingFemaleRabbits"/>, <seealso cref="StartingMaleRabbits"/>, <seealso cref="TargetRabbitCount"/>.
    /// 
    /// Příklad, kde sledujeme POUZE populaci samic:
    /// Začínáme s 1 samicí starou 2 měsíce
    /// Index je jejich věk (index 0 je věk v 0 měsících)
    /// [ 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0] Měsíc 0
    /// [ 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0] Měsíc 1
    /// [ 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0] Měsíc 2 - Při kroku 2 dosahuje samice plodnosti
    /// [ 7, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0] Měsíc 3 - Samice má poprvé králíky
    /// [ 7, 7, 0, 0, 0, 0, 1, 0, 0, 0, 0] Měsíc 4
    /// [ 7, 7, 7, 0, 0, 0, 0, 1, 0, 0, 0] Měsíc 5
    /// [ 7, 7, 7, 7, 0, 0, 0, 0, 1, 0, 0] Měsíc 6
    /// [ 7, 7, 7, 7, 7, 0, 0, 0, 0, 1, 0] Měsíc 7 - Další samice dospívají
    /// [56, 7, 7, 7, 7, 7, 0, 0, 0, 0, 1] Měsíc 8 - Další samice mají další králiky
    /// 
    /// Nezapomeň, že do populace se počítají samci a samice
    /// 
    /// Kód nebo volání tvého kódu by měl být v metodě Run <see cref="Run"/>, která by měla vracet počet měsíců
    /// Nicméně samotný kód můžeš rozložit do více metod nebo i tříd / souborů.
    /// Máme zde nachystanou třídu BunnyPopulation <see cref="BunnyGeneration"/>, kterou můžeš, ale nemusíš použít k řešení.
    /// </summary>
    class RabbitProblem
    {
        /// <summary>
        /// Počet králíků, které se narodí každý měsíc jedné plodné samici
        /// </summary>
        public const int MaleOffspring = 5;

        /// <summary>
        /// Počet králic, které se narodí každý měsíc jedné plodné samici
        /// </summary>
        public const int FemaleOffspring = 7;

        /// <summary>
        /// Věk ve kterém králicí zemřou (v měsících)
        /// </summary>
        public const int MaxAge = 60; // 5 let

        /// <summary>
        /// Počet měsíců, než králík dospěje a začne být plodný
        /// </summary>
        public const int FemaleMaturityAge = 4;

        /// <summary>
        /// Stáří počátečních králíku v měsících
        /// </summary>
        public const int RabbitStartAge = 2;

        /// <summary>
        /// Startovní počet králičích samců
        /// </summary>
        public readonly int StartingMaleRabbits;

        /// <summary>
        /// Startovní počet králičích samic
        /// </summary>
        public readonly int StartingFemaleRabbits;

        /// <summary>
        /// Cílový počet králíků
        /// </summary>
        public readonly long TargetRabbitCount;


        public RabbitProblem(int startingMaleRabbits, int startingFemaleRabbits, long targetRabbitCount)
        {
            StartingMaleRabbits = startingMaleRabbits;
            StartingFemaleRabbits = startingFemaleRabbits;
            TargetRabbitCount = targetRabbitCount;
            ValidateInputParameters();
        }

        /// <summary>
        /// Validates input data, so that we do not start the simulation with invalid inputs resulting in incorrect results.
        /// </summary>
        private void ValidateInputParameters()
        {
            if (StartingMaleRabbits < 0)
                throw new ArgumentOutOfRangeException(nameof(StartingMaleRabbits), "Starting male count must be non-negative.");
            if (StartingFemaleRabbits < 0)
                throw new ArgumentOutOfRangeException(nameof(StartingFemaleRabbits), "Starting female count must be non-negative.");
            if (TargetRabbitCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(TargetRabbitCount), "Target rabbit count must be positive.");
        }

        /// <summary>
        /// Spustí simulaci králičí populace
        /// </summary>
        /// <returns>Počet měsiců, za který dosáhne populace králiků dané hodnoty</returns>
        public int Run()
        {
            // Check the initial configuration to handle an edge case, where the goal is satisfied at the start of it
            long initialCount = StartingMaleRabbits + StartingFemaleRabbits;
            if (initialCount >= TargetRabbitCount)
                return 0;

            // Initialize the list with our initial rabbit population
            var generations = new List<BunnyGeneration>
            {
                new BunnyGeneration(StartingFemaleRabbits, StartingMaleRabbits, RabbitStartAge)
            };

            var month = 0;
            while (true)
            {
                month++;

                // Step 1: Fertile females reproduce
                long newFemales = 0, newMales = 0;
                foreach (var generation in generations)
                {
                    var (females, males) = generation.MakeBabies();
                    newFemales += females;
                    newMales += males;
                }

                // Step 2: Age existing generations, remove those that reached MaxAge
                generations.ForEach(g => g.Age++);
                generations.RemoveAll(g => g.Age >= MaxAge);

                // Newborns join at age 0 (not aged this month)
                if (newFemales > 0 || newMales > 0)
                    generations.Add(new BunnyGeneration(newFemales, newMales, age: 0));

                // Step 3: Count total population
                var totalPopulation = generations.Sum(gen => gen.CountTotal);

                if (totalPopulation >= TargetRabbitCount)
                    return month;
            }
        }
    }


    /// <summary>
    /// Třída, kterou můžeš a nemusís využít pro řešení
    /// Reprezentuje 1 generaci (králíky narozené ve stejném měsíci)
    /// </summary>
    public class BunnyGeneration
    {
        /// <summary>
        /// Věk králíků v měsících
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// Počet samců v generaci
        /// </summary>
        public long CountMales { get; set; }

        /// <summary>
        /// Počet samic v generaci
        /// </summary>
        public long CountFemales { get; set; }

        /// <summary>
        /// Celkový počet králíků v generaci
        /// </summary>
        public long CountTotal => CountFemales + CountMales;

        /// <summary>
        /// Konstruktor populace :)
        /// Nezapomeň pak doplnit počet samců a samic
        /// </summary>
        public BunnyGeneration()
        {
            Age = 0;
        }

        public BunnyGeneration(long females, long males, int age = 0)
        {
            CountFemales = females;
            CountMales = males;
            Age = age;
        }

        /// <summary>
        /// Metoda která u populace udělá vrh
        /// </summary>
        /// <returns>Vrací tuple kde jako Item1 je počet samic a jako Item2 je počet samců</returns>
        public (long, long) MakeBabies()
        {
            if (Age >= RabbitProblem.FemaleMaturityAge)
            {
                return (CountFemales * RabbitProblem.FemaleOffspring, CountFemales * RabbitProblem.MaleOffspring);
            }
            return (0, 0);
        }
    }
}
