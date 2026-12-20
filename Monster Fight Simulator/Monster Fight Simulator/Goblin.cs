using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monster_Fight_Simulator
{
    /// <summary>
    /// Here is the Goblin class created,
    /// that inherits from the MonsterBase.
    /// The goblin has a random chance to 
    /// Backstab his enemy, ignoring the DP.
    /// </summary>
    internal class Goblin : MonsterBase
    {
        /// <summary>
        /// A new instance of the Goblin class is created, with stats.
        /// </summary>
        public Goblin(string race, float hp, float ap, float dp, float s) : base(race, hp, ap, dp, s) { }

        /// <summary>
        /// The goblin has a standard attack and the chance,
        /// for a special attack.
        /// </summary>
        /// <param name="enemy">The monster that will be attacked</param>
        public override void Attack(MonsterBase enemy)
        {
            //The random chance for the special attack
            //is initaited here
            Random  random = new Random();
            int backStabbingChance = random.Next(1, 101);
            
            //Damage can only be dealt if it is higher than the defense points
            float damage = AP - enemy.DP;
            if (damage > 0)
            {
                //If damage was dealt, this will be printed
                Console.WriteLine($"{Race} attacks {enemy.Race} for {Math.Round(damage, 2)} damage.");
                enemy.TakeDamage(damage);
            }
            else
            {
                //When there was no damage dealt, there won't be a damage output
                Console.WriteLine($"The attack of the {Race} was to weak to damage the {enemy.Race}");
            }

            //There is a 40% chance for the special attack
            //to happen each round
            if (backStabbingChance <= 40)
            {
                //The backstab attack is only a half of
                //the normal damage, but it ignores armor
                damage = AP / 2;
                Console.WriteLine($"{Race} sneakily backstabs {enemy.Race}, ignoring the amor " +
                    $"and dealing {Math.Round(damage, 2)} damage.");
                enemy.TakeDamage(damage);
            }
        }
    }
}
