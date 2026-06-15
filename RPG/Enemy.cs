using RPG;
using System;

public class Enemy
{
	private string Name = "スライム";
	private int HP = 50;
	private int attackPower = 10;

    public int Attack()
    {
        Random rnd = new Random();
        return  rnd.Next(1, attackPower);
;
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
