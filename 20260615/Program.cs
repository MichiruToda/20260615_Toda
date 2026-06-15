namespace _20260615
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DrinkStock drinkStock = new DrinkStock();

            while (true)
            {
                Console.WriteLine("番号を入力してください。");
                Console.WriteLine("1：在庫追加");
                Console.WriteLine("2：在庫確認");
                Console.WriteLine("3：合計本数表示");
                Console.WriteLine("0：終了");

                int input = int.Parse(Console.ReadLine());
                switch (input)
                {
                    case 1:
                        Console.WriteLine("在庫を追加したい飲み物番号を入力してください。");
                        Console.WriteLine("1:お茶　2：コーヒー　3：ジュース　4：水　5：スポーツドリンク");
                        int drinkType = int.Parse(Console.ReadLine());
                        Console.WriteLine("追加する本数を入力してください。");
                        int drinkCount = int.Parse(Console.ReadLine());
                        drinkStock.AddDrink(drinkType, drinkCount);
                        break;

                    case 2:
                        Console.WriteLine("在庫確認する飲み物番号を入力してください。");
                        int drinkNum = int.Parse(Console.ReadLine());
                        Console.WriteLine(drinkStock.GetCount(drinkNum) + "本");
                        break;

                    case 3:
                        Console.WriteLine(drinkStock.GetTotalCount() + "本");
                        break;

                    case 0:
                        return;

                }
            }
        }
    }
}
