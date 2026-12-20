using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monster_Fight_Simulator
{
    /// <summary>
    /// Here is the Vampire class created,
    /// that inherits from the MonsterBase.
    /// The vampire has a random chance to bite
    /// his enemy, this attack ignores DP and raises
    /// his own existing DP.
    /// </summary>
    internal class Vampire : MonsterBase
    {
        /// <summary>
        /// A new instance of the Vampire class is created, with stats.
        /// </summary>
        public Vampire(string race, float hp, float ap, float dp, float s) : base(race, hp, ap, dp, s) { }

        /// <summary>
        /// The vampire has a standard attack and the chance,
        /// for a special attack.
        /// </summary>
        /// <param name="enemy">The monster that will be attacked</param>
        public override void Attack(MonsterBase enemy)
        {
            //The random chance for the special attack
            //is initaited here
            Random random = new Random();
            int defenseUpChance = random.Next(1, 101);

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

            //There is a 60% chance for the special attack
            //to happen each round
            if (defenseUpChance <= 60)
            {
                //The bite attack is only a quarter of
                //the normal damage, but it ignores armor
                //and raises existent DP, by a tenth 
                float bite;
                bite =  DP / 10;
                DP = DP + bite;
                damage = AP / 4;
                Console.WriteLine($"The vampire bit his enemy for {Math.Round(damage, 2)}, ignoring the armor" +
                    $" and raised his  Defense Points to {Math.Round(DP, 2)}.");
                enemy.TakeDamage(damage);
            }
            
        }
    }
}