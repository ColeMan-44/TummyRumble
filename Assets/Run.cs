using System;
using System.Collections.Generic;

// The entire game state is serializable, including the shuffle and the route.
// A save between two rounds resumes with the same hand and next draw.
[Serializable]
public sealed class Run
{
    public enum Phase { Map, Fight, Draft, Snack, Won, Lost }
    public Phase State;
    public int Seed, Stage, Stop, Hp, MaxHp = 42, Enemy, MaxEnemy, Turn, Gas, Combo,
        Best, Intent, Threat, Redraws, OneUps, RandomState;
    public List<int> Deck = new List<int> { 0, 1, 2, 0, 1, 2, 3, 4, 5 };
    public List<int> Hand = new List<int>(), DrawPile = new List<int>(), Discard = new List<int>();
    public List<int> Offers = new List<int>(), Snacks = new List<int>(), Treats = new List<int>();
    public List<int> Route = new List<int>();
    public int[] Locations = { 0, 1, 2, 3, 4, 5 };

    public const int SkipHeal = 9, WinHeal = 5, UpgradeBoost = 3,
        MaxComboBonus = 3, CounterBlock = 5, CounterBoost = 2;
    public static readonly int[] Targets = { 26, 32, 39, 45, 54, 72 };
    public static readonly string[] Stops = {
        "Hot Dog Contest", "Soda Fountain", "Chili Cook-Off", "Cheese Festival",
        "Bean Buffet", "Taco Truck", "Thanksgiving Dinner"
    };
    public static readonly string[] Rivals = {
        "Frankie", "Izzy Fizz", "Pepper Jack", "Brie", "Bean Bandit", "Guac Star", "Uncle Thunder"
    };

    // The index matches the doodle sheet. Modulo three gives Bonk, Fort, Fart.
    // An upgraded copy has the same index plus Cards.Length.
    public static readonly string[] Cards = {
        "Bazoonka", "Armored Elephant", "Tiny Fart",
        "Roller Rex", "Pillow Fort", "Chili Blast",
        "Moon Slam", "Mirror Snail", "Butt Trumpet",
        "Socktopus", "Grandma's Purse", "Space Beans",
        "Super Crab", "Nose Plugs", "Rainbow Stink",
        "UFO Cow", "Cone Wizard", "Black Hole Fart"
    };
    public static readonly string[] Lines = {
        "I have a BAZOONKA! It shoots confetti!",
        "Well, MY elephant wears armor!",
        "Well, I farted. It fits through the cracks.",
        "My T. rex has skates. And NO brakes!",
        "I live in a fort of stolen pillows!",
        "I ate the WHOLE chili cook-off!",
        "I called the moon. It's coming down!",
        "My snail says it bounces back to YOU!",
        "I play the trumpet. Guess which end!",
        "I have EIGHT feet. ALL in gym socks!",
        "Grandma has EVERYTHING in here!",
        "I ate beans from the planet Poot!",
        "My crab can pinch the whole universe!",
        "Too bad I unplugged my nose!",
        "I can fart in seven colors!",
        "I brought a flying saucer. And a cow.",
        "My wizard says you can't park here!",
        "My fart eats OTHER farts!"
    };
    public static readonly int[] Power = {
        7, 4, 5, 6, 3, 7, 9, 4, 7, 6, 4, 5, 7, 5, 8, 9, 5, 8
    };
    public static readonly string[] Rules = {
        "+3 on turn one", "Block 4", "Gain 2 gas",
        "+4 with a combo", "Block 3, gain 2 gas", "Gain 1 gas",
        "+5 vs half HP\nor less", "Block 2, add half\ntheir attack", "Double gas bonus",
        "+3 per combo\n(up to +9)", "Block 5\nGain a redraw", "Gain 4 gas",
        "+5 on a one-up", "Block 3\nStop all farts", "+4 on a one-up",
        "+4 at half HP\nor less", "Block 2, gain 3 gas", "Triple gas bonus\nUse up all gas"
    };

    public static readonly string[] Items = {
        "Power Pancake", "Extra Fries", "Pickle Battery", "Hard-Boiled Egg", "Bubble Gum", "Moon Cheese"
    };
    public static readonly string[] Effects = {
        "Deal 3 more damage with every Bonk.",
        "Start each fight with two extra redraws.",
        "Start each fight with 3 gas.",
        "Block 1 more damage every round.",
        "Gain 1 gas every time you one-up a rival.",
        "Your Fort cards deal 4 more damage."
    };

    // Each rival has a repeating repertoire and a different attack rhythm.
    static readonly int[,] Moves = {
        { 0, 1, 2, 3 }, { 8, 7, 0, 14 }, { 5, 12, 4, 6 },
        { 10, 16, 15, 2 }, { 11, 13, 9, 17 }, { 3, 5, 1, 8 },
        { 6, 7, 11, 12 }
    };
    static readonly int[,] Rhythm = {
        { 0, 0, 0, 1 }, { -2, -1, 0, 4 }, { -2, 0, 1, 3 },
        { 1, -2, 2, -1 }, { 0, -1, -1, 3 }, { 2, -2, 2, -2 },
        { 0, 2, -1, 3 }
    };
    static readonly int[] Incoming = { 6, 7, 8, 9, 10, 11 };

    public Run() : this(1) {}

    public Run(int seed)
    {
        Hp = MaxHp;
        Seed = seed;
        RandomState = seed == 0 ? 123456789 : seed;
        for (int i = Locations.Length - 1; i > 0; --i)
        {
            int j = Next(i + 1);
            int swap = Locations[i];
            Locations[i] = Locations[j];
            Locations[j] = swap;
        }
    }

    // xorshift32 keeps the shuffle independent of Unity and .NET versions.
    int Next(int count)
    {
        uint x = unchecked((uint)RandomState);
        x ^= x << 13;
        x ^= x >> 17;
        x ^= x << 5;
        RandomState = unchecked((int)x);
        return (int)(x % count);
    }

    // Missed rivals rejoin the trail later. Future forks show the unchosen
    // rival from each earlier pair as the player settles those choices.
    int Other(int stage)
    {
        int first = Node(stage, 0);
        return Route.Count > stage && Route[stage] == first ? Node(stage, 1) : first;
    }

    public int Node(int stage, int lane)
    {
        if (stage < 0 || stage > 5 || lane < 0 || lane > 1) return -1;
        if (stage < 3) return Locations[stage * 2 + lane];
        if (stage == 5) return lane == 0 ? 6 : -1;
        return Other((stage - 3) * 2 + lane);
    }

    public void Travel(int lane)
    {
        int next = Node(Stage, lane);
        if (State != Phase.Map || next < 0) return;
        Stop = next;
        Route.Add(Stop);
        Enemy = MaxEnemy = Targets[Stage];
        Gas = Snacks.Contains(2) ? 3 : 0;
        Combo = 0;
        Turn = 1;
        Redraws = Snacks.Contains(1) ? 3 : 1;
        State = Phase.Fight;
        Hand.Clear();
        Discard.Clear();
        DrawPile.Clear();
        DrawPile.AddRange(Deck);
        if (Stage == 0)
        {
            // Give the player one of each response for the opening lesson.
            for (int i = 0; i < 3; ++i)
            {
                DrawPile.Remove(i);
                Hand.Add(i);
            }
        }
        FillHand();
        Announce();
    }

    void Announce()
    {
        int beat = (Turn - 1) % 4;
        Threat = Stop == 6 && Turn > 4 ? (Turn % 2 == 1 ? 17 : 16) : Moves[Stop, beat];
        Intent = Incoming[Stage] + Rhythm[Stop, beat] + (Turn - 1) / 4;
    }

    void FillHand()
    {
        while (Hand.Count < 4)
        {
            if (DrawPile.Count == 0)
            {
                DrawPile.AddRange(Discard);
                Discard.Clear();
            }
            int index = Next(DrawPile.Count);
            Hand.Add(DrawPile[index]);
            DrawPile.RemoveAt(index);
        }
    }

    void NewHand()
    {
        Discard.AddRange(Hand);
        Hand.Clear();
        FillHand();
    }

    public void Redraw()
    {
        if (State != Phase.Fight || Redraws <= 0) return;
        Redraws--;
        NewHand();
    }

    public bool Counter(int id) => id % 3 == (Threat + 1) % 3;

    public int BasePower(int id) => Power[id % Cards.Length] + (id >= Cards.Length ? UpgradeBoost : 0);

    public int Damage(int id)
    {
        int hit = BasePower(id) + (Counter(id) ? CounterBoost : 0);
        if (id % 3 == 0 && Snacks.Contains(0)) hit += 3;
        if (id % 3 == 1 && Snacks.Contains(5)) hit += 4;
        if (id % 3 == 2) hit += Gas;
        switch (id % Cards.Length)
        {
            case 0: if (Turn == 1) hit += 3; break;
            case 3: if (Combo > 0) hit += 4; break;
            case 6: if (2 * Enemy <= MaxEnemy) hit += 5; break;
            case 7: hit += Intent / 2; break;
            case 8: hit += Gas; break;
            case 9: hit += 3 * Math.Min(3, Combo); break;
            case 12: if (Counter(id)) hit += 5; break;
            case 14: if (Counter(id)) hit += 4; break;
            case 15: if (2 * Hp <= MaxHp) hit += 4; break;
            case 17: hit += Gas * 2; break;
        }
        return hit;
    }

    public int Hurt(int id)
    {
        if (Damage(id) >= Enemy) return 0;
        int block = Counter(id) ? CounterBlock + Math.Min(Combo, MaxComboBonus) : 0;
        if (Snacks.Contains(3)) block++;
        switch (id % Cards.Length)
        {
            case 1: block += 4; break;
            case 4: block += 3; break;
            case 7: case 16: block += 2; break;
            case 10: block += 5; break;
            case 13: if (Threat % 3 == 2) return 0; block += 3; break;
        }
        return Math.Max(0, Intent - block);
    }

    public void Play(int slot)
    {
        if (State != Phase.Fight || slot < 0 || slot >= Hand.Count) return;
        int id = Hand[slot];
        // Compute from exactly the same pre-play values as the player's preview.
        int hit = Damage(id);
        int hurt = Hurt(id);
        Enemy = Math.Max(0, Enemy - hit);
        Hp = Math.Max(0, Hp - hurt);
        if (id % 3 == 2) Best = Math.Max(Best, hit);

        switch (id % Cards.Length)
        {
            case 2: case 4: Gas += 2; break;
            case 5: Gas++; break;
            case 10: Redraws++; break;
            case 11: Gas += 4; break;
            case 16: Gas += 3; break;
            case 17: Gas = 0; break;
        }
        if (Counter(id))
        {
            Combo++;
            OneUps++;
            if (Snacks.Contains(4)) Gas++;
        }
        else Combo = 0;

        if (Hp == 0) State = Phase.Lost;
        else if (Enemy == 0)
        {
            Stage++;
            if (Stage == Targets.Length) State = Phase.Won;
            else
            {
                State = Phase.Draft;
                Hp = Math.Min(MaxHp, Hp + WinHeal);
                Offers.Clear();
                // Each reward includes a Bonk, a Fort and a Fart.
                for (int type = 0; type < 3; type++) Offers.Add(6 + Next(4) * 3 + type);
            }
        }
        else
        {
            Turn++;
            NewHand();
            Announce();
        }
    }

    public void Pick(int id)
    {
        if (State != Phase.Draft || (id != -1 && !Offers.Contains(id))) return;
        if (id == -1) Hp = Math.Min(MaxHp, Hp + SkipHeal);
        else Deck.Add(id);
        Offers.Clear();
        if (Stage == 2 || Stage == 4)
        {
            State = Phase.Snack;
            Treats.Clear();
            while (Treats.Count < 2)
            {
                int item = Next(Items.Length);
                if (!Snacks.Contains(item) && !Treats.Contains(item)) Treats.Add(item);
            }
        }
        else State = Phase.Map;
    }

    public void Eat(int id)
    {
        if (State != Phase.Snack || !Treats.Contains(id)) return;
        Snacks.Add(id);
        Treats.Clear();
        State = Phase.Map;
    }

    public void Upgrade(int deckIndex)
    {
        if (State != Phase.Snack || deckIndex < 0 || deckIndex >= Deck.Count ||
            Deck[deckIndex] >= Cards.Length) return;
        Deck[deckIndex] += Cards.Length;
        Treats.Clear();
        State = Phase.Map;
    }
}
