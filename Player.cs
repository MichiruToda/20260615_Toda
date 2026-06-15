using System;

public class Player
{
    private string "勇者";
    private int HP　100;
    private int attackPower 20;

    public int Attack()
    {
        Random rnd = new Random();
        int randomValue = rnd.Next(0, 20);
        Console.WriteLine(randomValue);

    }


}
