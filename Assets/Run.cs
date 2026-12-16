using System;
using System.Collections.Generic;

public class Run
{
    public enum Phase { Map, Fight, Draft, Won, Lost }
    public Phase State;
    public static readonly string[] Stops = {
        "Hot Dog Contest", "Soda Fountain", "Chili Cook-Off", "Cheese Festival",
        "Bean Buffet", "Taco Truck", "Thanksgiving Dinner"
    };
    public static readonly string[] Rivals = {
        "Frank the Tank", "Fizz Kid", "Pepper Jack", "The Big Brie",
        "Bean Bandit", "Guac Star", "Uncle Thunder"
    };
    public static readonly string[] Cards = {
        "Toot", "Nose Plugs", "Beans", "Bass Drop", "Box Fan",
        "Double Dip", "Hot Sauce", "Backdraft", "Root Beer", "Dutch Oven"
    };
    public static readonly string[] Rules = {
        "Fart for 6", "Block 6", "+4 gas", "Fart for 13", "Block 9\n+2 gas",
        "Fart for 5 twice", "+7 gas\nLose 2 HP", "Fart for 4\n+ your block",
        "+2 gas\nDraw 2", "Fart for 10\nDouble gas bonus"
    };
    public static readonly int[] Costs = {1,1,1,2,1,2,0,1,0,2};
    public readonly List<int> Deck = new List<int>{0,0,0,1,1,1,2,2,3,3};
    public readonly List<int> Hand = new List<int>(), Offers = new List<int>();
    readonly List<int> draw = new List<int>(), discard = new List<int>();
    readonly Random rng;
    public int Hp = 42, Stage, Stop, Enemy, Turn, Energy, Gas, Block, Best;
    public string Log = "Build gas to boost every fart this fight.";
    public int Intent => new[]{6,4,8,5,10,7,10}[Stop] + Turn / 3 * 3 +
        (Turn % 3 == 2 ? (Stop % 2 == 1 ? 11 : 5) : 0);
    public int Target(int i) => new[]{27,31,36,40,45,49,70}[i];

    public Run(int seed) { rng = new Random(seed); }

    public void Travel(int i)
    {
        if (State != Phase.Map || i < Stage*2 || i > Math.Min(Stage*2+1,6)) return;
        Stop = i;
        Enemy = Target(i);
        Gas = Turn = Block = 0;
        Hand.Clear();
        discard.Clear();
        draw.Clear();
        draw.AddRange(Deck);
        State = Phase.Fight;
        Log = "Gas adds damage to each hit until this fight ends.";
        Deal();
    }

    void Deal()
    {
        Energy = 3;
        discard.AddRange(Hand);
        Hand.Clear();
        Draw(5);
    }

    void Draw(int count)
    {
        while (count-- > 0 && Hand.Count < 7)
        {
            if (draw.Count == 0)
            {
                draw.AddRange(discard);
                discard.Clear();
            }
            if (draw.Count == 0) return;
            int index = rng.Next(draw.Count);
            Hand.Add(draw[index]);
            draw.RemoveAt(index);
        }
    }

    public int Play(int slot)
    {
        if (State != Phase.Fight || slot < 0 || slot >= Hand.Count) return 0;
        int c = Hand[slot];
        if (Energy < Costs[c]) return 0;
        Energy -= Costs[c];
        Hand.RemoveAt(slot);
        int hit = 0;
        switch (c)
        {
            case 0: hit = 6 + Gas; break;
            case 1: Block += 6; break;
            case 2: Gas += 4; break;
            case 3: hit = 13 + Gas; break;
            case 4: Block += 9; Gas += 2; break;
            case 5: hit = (5 + Gas)*2; break;
            case 6: Gas += 7; Hp -= 2; break;
            case 7: hit = 4 + Block + Gas; break;
            case 8: Gas += 2; Draw(2); break;
            case 9: hit = 10 + Gas*2; break;
        }
        discard.Add(c);
        Best = Math.Max(Best, hit);
        Enemy -= hit;
        Log = Cards[c] + "   /   " + (hit > 0 ? hit + " damage!" : Rules[c].Replace("\n", "   "));
        if (Hp <= 0) State = Phase.Lost;
        else if (Enemy <= 0)
        {
            if (++Stage == 4) State = Phase.Won;
            else
            {
                State = Phase.Draft;
                Hp = Math.Min(42, Hp + 7);
                Offers.Clear();
                while (Offers.Count < 3)
                {
                    int id = rng.Next(4, Cards.Length);
                    if (!Offers.Contains(id)) Offers.Add(id);
                }
            }
        }
        return hit;
    }

    public void Pick(int id)
    {
        if (State != Phase.Draft || (id != -1 && !Offers.Contains(id))) return;
        if (id == -1) Hp = Math.Min(42, Hp + 12);
        else Deck.Add(id);
        State = Phase.Map;
    }

    public void EndTurn()
    {
        if (State != Phase.Fight) return;
        int damage = Math.Max(0, Intent - Block);
        Hp -= damage;
        Log = Rivals[Stop] + " dealt " + damage + " damage.";
        Block = 0;
        Turn++;
        if (Hp <= 0) State = Phase.Lost;
        else Deal();
    }
}
