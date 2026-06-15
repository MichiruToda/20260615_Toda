namespace RPG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player();
            Enemy enemy = new Enemy();


            while (true)
            {
                Console.WriteLine("メニュー");
                Console.WriteLine("1:攻撃");
                Console.WriteLine("2:ステータス確認");
                Console.WriteLine("0:終了");
                int input = int.Parse(Console.ReadLine());

                switch (input)
                {
                    case 1:
                        
                        int i =player.Attack();
                        enemy.hp(i);
                        Console.WriteLine($"敵に{i}ダメージ加えた！");
                        Console.WriteLine($"敵のHP：{enemy.hp()}");
                        
                        
                        if (enemy.hp() <= 0)
                        {
                            Console.WriteLine($"スライムを倒した！");
                            Console.WriteLine("ゲームクリア！");
                            return;
                        }
                        else
                        { 
                            int l = enemy.Attack();
                            player.hp(l);
                            Console.WriteLine($"{l}ダメージくらった！");
                            Console.WriteLine($"プレイヤーのHP：{player.hp()}");
                            if (player.hp() <= 0)
                            {
                                
                                Console.WriteLine("勇者は倒れた...");
                                Console.WriteLine("ゲームオーバー");
                                return;
                            }
                        }

                        break;

                    case 2:
                        Console.WriteLine("【勇者】");
                        Console.WriteLine($"HP:{player.hp()}");

                        Console.WriteLine("【スライム】");
                        Console.WriteLine($"HP:{enemy.hp()}");

                        break;

                    case 0:
                        return;
                }
            }
        }
    }
}
