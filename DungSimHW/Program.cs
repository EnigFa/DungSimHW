using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DungSimHW.Models;
using DungSimHW.Services;

namespace DungSimHW;

class Program
{
    static async Task Main()
    {
        var heroes = new List<Hero>
        {
            new("Alice", Health: 100, Power: 75),
            new("Bob",   Health: 80,  Power: 40)
        };

        var quests = new List<Quest>
        {
            new("Mage Tower",  DifficultyLevel: 60, Bonus: 150, Duration: TimeSpan.FromSeconds(1.5)),
            new("Dragon Cave", DifficultyLevel: 90, Bonus: 300, Duration: TimeSpan.FromSeconds(5))
        };

        var service = new DungeonService();

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));

        var task1 = service.RunQuestAsync(heroes[0], quests[0], cts.Token);
        var task2 = service.RunQuestAsync(heroes[1], quests[1], cts.Token);

        var allTasks = new List<Task<string>> { task1, task2 };

        while (allTasks.Count > 0)
        {
            Task<string> finished = await Task.WhenAny(allTasks);
            allTasks.Remove(finished);
            await finished;
        }

        await Task.WhenAll(task1, task2);

        Console.WriteLine("All quests finished.");
    }
}