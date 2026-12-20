using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monster_Fight_Simulator
{
    /// <summary>
    /// This will be the base class for the monsters,
    /// they will inherit from this MonsterBase class.
    /// </summary>
    public abstract class MonsterBase
    {
        public float HP { get; set; }
        public float AP { get; set; }
        public float DP { get; set; }
        public float S { get; set; }
        public string Race { get; set; }

        /// <summary>
        /// This will set the new instance of the MonsterBase class,
        /// with all the stats.
        /// </summary>
        /// <param name="race">Race</param>
        /// <param name="hp">HealthPoints</param>
        /// <param name="ap">AttackPoints</param>
        /// <param name="dp">DefensePoints</param>
        /// <param name="s">Speed</param>
        public MonsterBase(string race, float hp, float ap, float dp, float s)
        {
            Race = race;
            HP = hp;
            AP = ap;
            DP = dp;
            S = s;
        }

        /// <summary>
        /// An abstract Attack method that each monster will
        /// override in their own classes.
        /// The attack will be directed towards 
        /// the different monster/"enemy".
        /// </summary>
        /// <param name="enemy">The monster that will be attacked</param>
        abstract public void Attack(MonsterBase enemy);

        /// <summary>
        /// The method that is triggered,
        /// when an attack caused damage
        /// </summary>
        /// <param name="damage"></param>
        public void TakeDamage(float damage)
        {
            // Damage will be taken directly to health, if positive
            if (damage > 0)
            {
                //HP will be substracted
                HP -= damage;
                Console.WriteLine($"{Race} takes {Math.Round(damage, 2)} damage, remaining HP: {Math.Round(HP, 2)}");
            }
            //When ther defense points of the defender were too high,
            //this will print
            else
            {
                Console.WriteLine($"{Race}'s defense is too high! No damage taken.");
            }
        }
    }
}