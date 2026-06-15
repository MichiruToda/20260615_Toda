using System;
using System.Security.Cryptography.X509Certificates;

public class DrinkStock
{
	public int tea = 0;
	public int coffe = 0;
	public int juice = 0;
	public int water = 0;
	public int sd = 0;


	public void AddDrink(int drinkType, int drinkCount)
	{
		switch (drinkType)
		{
			case 1:
				tea += drinkCount;
				break;
			case 2:
				coffe += drinkCount;
				break;
			case 3:
				juice += drinkCount;
				break;
			case 4:
				water += drinkCount;
				break;
			case 5:
				sd += drinkCount;
				break;
		}
	}
	public int GetCount(int drinkType)
	{
		int count = 0;
		switch (drinkType)
		{
			case 1:
				count += tea;
				break;
			case 2:
				count += coffe;
				break;
			case 3:
				count += juice;
				break;
			case 4:
				count += water;
				break;
			case 5:
				count += sd;
				break;
		}
		return count;
	}
	public int GetTotalCount()
	{
		return tea+coffe+juice+water+sd;
	}


}