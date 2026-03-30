using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungSimHW.Models;

record Hero(string Name, int Health, int Power);
record Quest(string Title, int DifficultyLevel, int Bonus, TimeSpan Duration);