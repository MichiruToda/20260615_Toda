using RPG;
using System;

public class Player
{
    string Name = "勇者";
    int HP　= 100;
    int attackPower = 20;

    public int Attack()
    {
        Random rnd = new Random();
        return rnd.Next(1, attackPower);
 
    }
    public int hp(int attack)
    {
        return HP -= attack;

    }

    public int hp()
    {
        return HP;
    }
}

