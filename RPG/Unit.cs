using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace RPG
{
    public class Unit
    {
        
        private string Name;
        private int HP;
        private int attackPower;

        //Attackメソッド
        public int Attack()
        {
            Random rnd = new Random();
            rnd.Next(1, attackPower);
           
            return HP;
        }

        public int hp(int attack)
        {
            return HP -= attack;

        }
    }
}
