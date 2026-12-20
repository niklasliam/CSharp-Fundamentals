using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monster_Fight_Simulator
{
    /// <summary>
    /// Here is the Orc class created,
    /// that inherits from the MonsterBase.
    /// The orc has 3 different typs of
    /// critical hits, that have a random
    /// chance to happen.
    /// </summary>
    internal class Orc : MonsterBase
    {
        /// <summary>
        /// A new instance of the Orc class is created, with stats.
        /// </summary>
        public Orc(string race, float hp, float ap, float dp, float s) : base(race, hp, ap, dp, s) { }

        //// <summary>
        /// The orc has a standard attack and the chance,
        /// for a special attack.
        /// </summary>
        /// <param name="enemy">The monster that will be attacked</param>
        public override void Attack(MonsterBase enemy)
        {
            //The random chance for the special attack
            //is initaited here
            Random random = new Random();
            int pureRageChance = random.Next(1, 101);

            //The chance for this crit to happen
            if (pureRageChance <= 1)
            {
                AP = enemy.HP;
                float damage = AP;
                Console.WriteLine($"{Race} completely oblierates {enemy.Race} for {Math.Round(damage, 2)} damage.");
                enemy.TakeDamage(damage);
            }
            //The chance for this crit to happen
            else if (pureRageChance >1 && pureRageChance <= 21 ) 
            {
                float critDamage = AP * 5;
                float damage = critDamage - enemy.DP;
                Console.WriteLine($"{Race} critically wounds {enemy.Race} for {Math.Round(damage, 2)} damage.");
                enemy.TakeDamage(damage);
            }
            //The chance for this crit to happen
            else if (pureRageChance > 21 && pureRageChance <= 51)
            {
                float critDamage = AP * 3;
                float damage = critDamage - enemy.DP;
                Console.WriteLine($"{Race} critically wounds {enemy.Race} for {Math.Round(damage, 2)} damage.");
                enemy.TakeDamage(damage);
            }
            //Default attack
            else if (pureRageChance > 51)
            {
                //Damage can only be deat if it is higher than the defense points
                float damage = AP - enemy.DP;
                if (damage > 0)
                {
                    Console.WriteLine($"{Race} attacks {enemy.Race} for {Math.Round(damage, 2)} damage.");
                    enemy.TakeDamage(damage);
                }
                else
                {
                    //When there was no damage dealt, there won't be a damage output
                    Console.WriteLine($"The attack of the {Race} was to weak to damage the {enemy.Race}");

                }
            } 
        }
    }
}
