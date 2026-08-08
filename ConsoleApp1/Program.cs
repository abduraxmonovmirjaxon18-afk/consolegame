namespace ConsoleApp1
{
    class Character
    {
        public string name { get; set; }
        public int maxhealth { get; set; }
        public int enemydamage { get; set; }

       
        public Character(string name, int maxhealth, int maxdamage)
        {
            this.name = name;
            this.maxhealth = maxhealth;
            this.enemydamage = maxdamage;
        }
        public int Attack(Random rng)
        {
            return rng.Next(20, enemydamage+1);
        }
        public void TakeDamage(int damage)
        {
            maxhealth -= damage;
            if (maxhealth < 0) 
                maxhealth = 0;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            bool Alicegethit = true;
      
            Random rng = new Random();
            Character player = new Character("Hero", 100, 25);
            Character enemy = new Character("Goblin", 180, 24);
            Character companion = new Character("Alice", 200, 22);

            Console.WriteLine($"A wild {enemy.name} appears!");
            Console.WriteLine("Save Alice!!");

            while (player.maxhealth > 0 && enemy.maxhealth > 0)
            {
                Console.WriteLine($"\nYour Hp: {player.maxhealth} | {enemy.name} HP: {enemy.maxhealth}");
                Console.Write("Choose an action: (1) Attack (2) Heal: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    int maxdamage = player.Attack(rng);
                    enemy.TakeDamage(maxdamage);
                    Console.WriteLine($"you hit the {enemy.name} for {maxdamage}");
                }
                else if (choice == "2")
                {
                    int healamount;
                    int healchance = rng.Next(1, 101);
                    if (healchance > 83)
                         healamount = 75;
                    else
                        healamount = rng.Next(20, 25);

                    player.maxhealth += healamount;
                    Console.WriteLine($"You healed for {healamount} HP");
                }
                else
                {
                    Console.WriteLine("Your attempt distrupted by your awfull keyboard handling");
                   
                }
                if (enemy.maxhealth > 0)
                {
                    int enemydamage = rng.Next(14, 24);
                    player.TakeDamage(enemydamage);
                    Console.WriteLine($"{enemy.name} strikes for {enemydamage}");
                }
                if (enemy.maxhealth < 10 )
                {
                    Console.WriteLine("you have saved Alice");
                    enemy.maxhealth = 650;
                    enemy.enemydamage = 35;
                    Console.WriteLine("Alice has joined your party! But Goblin is getting tankier");
                    Console.WriteLine("make sure to save both you and your companion");
                    while (enemy.maxhealth > 0 && player.maxhealth > 0 && companion.maxhealth > 0)
                    {
                        Console.WriteLine("let the alice handle for a while: Y|N");
                        Console.WriteLine("or to Heal press H");
                        choice = Console.ReadLine();
                        if (choice == "Y" || choice == "y")
                        {
                            int companiondamage = rng.Next(15, 23);
                            enemy.TakeDamage(companiondamage);
                            Alicegethit = true;
                            Console.WriteLine($"Alice hits the {enemy.name} for {companiondamage}");
                        }
                        else if (choice == "N" || choice == "n")
                        {
                            int maxdamage = player.Attack(rng);
                            enemy.TakeDamage(maxdamage);
                            Console.WriteLine($"you hit the {enemy.name} for {maxdamage}");
                            Alicegethit = false;
                        }
                        else if (choice == "H" || choice == "h") //  HEAL OPTION ADDED HERE
                        {
                            int healamount = rng.Next(10, 16);
                            player.maxhealth += healamount;
                            Alicegethit = false; // Goblin targets Hero while you heal
                            Console.WriteLine($"You healed for {healamount} HP!");
                        }
                        else
                        {
                            Console.WriteLine("Your attempt distrupted by your awfull keyboard handling");
                        }
                        if (enemy.maxhealth > 0 && Alicegethit == false)
                        {
                            int enemydamage = rng.Next(22, 35);
                            player.TakeDamage(enemydamage);
                            Console.WriteLine($"{enemy.name} strikes for {enemydamage}");
                            Console.WriteLine($"Your HP: {player.maxhealth} and Goblin's HP: {enemy.maxhealth}");

                        }
                        else if (enemy.maxhealth > 0 && Alicegethit)
                        {
                            int enemydamage = enemy.Attack(rng);
                            companion.TakeDamage(enemydamage);
                            Console.WriteLine($"{enemy.name} strikes for {enemydamage}");
                            Console.WriteLine($"Alice's HP: {companion.maxhealth} and Goblin's HP: {enemy.maxhealth}");
                        }

                    }

                    Console.WriteLine($"\n===========================================");
                    if (player.maxhealth > 0 && companion.maxhealth > 0)
                    {
                        Console.WriteLine("You have defeated the enemy! You and Alice are victorious!");
                    }
                    else { Console.WriteLine("You lose!"); }
                    break;
                }
            }
            if (player.maxhealth <= 0 || companion.maxhealth <= 0)
            {
                Console.WriteLine("You have been defeated! Game Over.");
            }
            else if (enemy.maxhealth <= 0)
            {
                Console.WriteLine($"You have defeated the {enemy.name}! Victory is yours!");
            }
        }
    }
}