using System;
using System.Threading;
using System.Threading.Tasks;
using DungSimHW.Models;

namespace DungSimHW.Services;

class DungeonService
{
    private readonly DateTime _startTime = DateTime.Now;

    private string Timestamp()
    {
        var elapsed = DateTime.Now - _startTime;
        return $"[{elapsed:mm\\:ss\\.fff}]";
    }

    public async Task<string> RunQuestAsync(Hero hero, Quest quest, CancellationToken ct)
    {
        Console.WriteLine($"{Timestamp()} {hero.Name} started \"{quest.Title}\"");

        try
        {
            await Task.Delay(quest.Duration, ct);

            var random = new Random();
            int roll = random.Next(1, 101);
            bool success = (hero.Power + roll) > quest.DifficultyLevel;

            string result = success
                ? $"{Timestamp()} {hero.Name} completed \"{quest.Title}\" — VICTORY! (+{quest.Bonus} gold)"
                : $"{Timestamp()} {hero.Name} failed \"{quest.Title}\" — DEFEAT!";

            Console.WriteLine(result);
            return result;
        }
        catch (OperationCanceledException)
        {
            string result = $"{Timestamp()} {hero.Name} retreated from \"{quest.Title}\" (timeout)";
            Console.WriteLine(result);
            return result;
        }
    }
}
