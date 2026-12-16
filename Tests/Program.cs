using System;
using System.Linq;
using System.Text.Json;

class Checks
{
    static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    static readonly JsonSerializerOptions Json = new JsonSerializerOptions { IncludeFields = true };
    static string Save(Run run) => JsonSerializer.Serialize(run, Json);
    static Run Load(string state) => JsonSerializer.Deserialize<Run>(state, Json);

    static void Matchups()
    {
        var r = new Run(5);
        r.Travel(0);
        r.Intent = 12;
        r.Threat = 0;
        Check(r.Counter(1) && !r.Counter(2) && !r.Counter(0), "Elephant vs Bazoonka");
        Check(r.Damage(1) == 6 && r.Hurt(1) == 3, "Fort blocks plus counter");
        r.Threat = 1;
        Check(r.Counter(2), "Tiny Fart vs Elephant");
        r.Threat = 2;
        Check(r.Counter(0) && r.Hurt(13) == 0, "Bazoonka and plugs vs Fart");
        r.Combo = 100;
        Check(r.Hurt(0) == 4, "Combo block cap");
        r.Hand[0] = 0;
        r.Play(0);
        Check(r.OneUps == 1 && r.Combo == 101, "Counter combo");
        r.Hand[0] = 2;
        r.Threat = 0;
        r.Play(0);
        Check(r.Gas == 2 && r.Combo == 0, "Gas gained after a fart, combo broken");
        Check(r.Damage(8) == 11 + (r.Counter(8) ? 2 : 0), "Trumpet uses double gas");
        r.Hand[0] = 17;
        int big = r.Damage(17);
        r.Play(0);
        Check(r.Best == big && r.Gas == 0, "Black hole spends gas and sets fart record");
    }

    static void Cards()
    {
        var r = new Run(16);
        r.Travel(0);
        r.Gas = 3;
        r.Combo = 2;
        r.Enemy = r.MaxEnemy = 100;
        r.Intent = 13;
        int n = Run.Cards.Length;
        Check(n == 18 && Run.Lines.Length == n && Run.Rules.Length == n &&
              Run.Power.Length == n, "Every drawing has text and stats");
        for (int id = 0; id < n; id++)
        {
            Check(Run.Lines[id].Length <= 50 && Run.Rules[id].Length <= 40, "Card text length");
            for (int threat = 0; threat < n; threat++)
            {
                r.Threat = threat;
                Check(r.Damage(id + n) == r.Damage(id) + Run.UpgradeBoost, "Upgrade increases damage");
                foreach (int card in new[] { id, id + n })
                {
                    r.Hand[0] = card;
                    Run copy = Load(Save(r));
                    copy.Play(0);
                    Check(copy.Hp == r.Hp - r.Hurt(card) && copy.Enemy == r.Enemy - r.Damage(card),
                        "Exact exchange preview for " + id + " vs " + threat);
                    Check(copy.Combo == (r.Counter(card) ? 3 : 0), "Counter chain length");
                }
            }
        }
    }

    static void Rewards()
    {
        var r = new Run(int.MinValue);
        r.Travel(0);
        r.Hp = r.Enemy = 1;
        Check(r.Hurt(0) == 0, "KO cancels retaliation");
        r.Play(0);
        Check(r.State == Run.Phase.Draft && r.Hp == 1 + Run.WinHeal, "Win heal");
        r.Pick(-1);
        Check(r.Hp == 1 + Run.WinHeal + Run.SkipHeal, "Skip heal");
        r.Travel(1);
        r.Enemy = 1;
        r.Play(0);
        int reward = r.Offers[0];
        r.Pick(reward);
        Check(r.State == Run.Phase.Snack && r.Deck.Last() == reward, "Draft and snack");
        Run copy = Load(Save(r));
        r.Upgrade(r.Deck.Count - 1);
        Check(r.Deck.Last() == reward + 18 && r.Snacks.Count == 0 && r.State == Run.Phase.Map,
            "Upgrade replaces just one copy");
        int choice = copy.Treats[1];
        copy.Eat(choice);
        Check(copy.Snacks.SequenceEqual(new[] { choice }) && copy.Deck.Last() == reward,
            "Snack replaces upgrade");
        copy.Snacks = Enumerable.Range(0, 6).ToList();
        copy.Travel(0);
        Check(copy.Gas == 3 && copy.Redraws == 3, "Starting snacks");
        copy.Threat = 0;
        copy.Intent = 11;
        Check(copy.Damage(0) == 13 && copy.Damage(1) == 10 && copy.Hurt(1) == 1, "Snack stats");
        copy.Hand[0] = 1;
        copy.Play(0);
        Check(copy.Gas == 4, "Bubble gum counter");
    }

    static void StateAndSaves()
    {
        Run r = new Run(0);
        string start = Save(r);
        r.Travel(2);
        r.Redraw();
        r.Pick(-1);
        r.Play(0);
        r.Upgrade(1);
        r.Eat(0);
        Check(Save(r) == start && Save(new Run(0)) == start, "Illegal actions ignored and seed stable");
        r.Travel(1);
        Run restored = Load(Save(r));
        foreach (var run in new[] { r, restored })
        {
            run.Redraw();
            Check(run.Redraws == 0 && run.Turn == 1, "Redraw cost");
            string before = Save(run);
            run.Travel(1);
            run.Play(-1);
            run.Play(4);
            run.Redraw();
            Check(Save(run) == before, "Redraw limit and invalid slots");
            while (run.State == Run.Phase.Fight) run.Play(0);
        }
        Check(Save(r) == Save(restored), "Save contains shuffle state");
        r = new Run(8);
        r.Travel(0);
        r.Hp = 1;
        r.Intent = 100;
        r.Play(0);
        Check(r.State == Run.Phase.Lost && r.Hp == 0, "Defeat");
    }

    static void Routes()
    {
        // Force quick victories to cover every branch, even if the simulated
        // strategies below lose before reaching the final fork.
        for (int path = 0; path < 32; path++)
        {
            var r = new Run(284);
            for (int stage = 0; stage < 6; stage++)
            {
                int lane = (path >> stage) & 1;
                if (stage == 5) r.Travel(1);
                Check(r.State == Run.Phase.Map, "Boss has one lane");
                r.Travel(lane);
                Check(r.Stop == r.Node(stage, lane), "Selected node");
                r.Enemy = 1;
                r.Play(0);
                if (r.State == Run.Phase.Draft) r.Pick(-1);
                if (r.State == Run.Phase.Snack) r.Eat(r.Treats[0]);
                for (int past = 0; past <= stage; past++)
                    Check(r.Node(past, (path >> past) & 1) == r.Route[past], "Completed route persists");
            }
            Check(r.State == Run.Phase.Won && r.Route.Distinct().Count() == 6, "Six distinct rivals");
        }
    }

    // Different play styles exercise fights, deck growth, and both snack choices.
    static int Simulate(int style)
    {
        int wins = 0;
        for (int seed = 1; seed <= 1000; seed++)
        {
            var r = new Run(seed);
            for (int stage = 0; stage < 6; stage++)
            {
                Check(r.Stage == stage && r.State == Run.Phase.Map, "Next fork");
                int left = r.Node(stage, 0);
                int right = r.Node(stage, 1);
                Check(!r.Route.Contains(left) && !r.Route.Contains(right) && left != right, "Fresh opponents");
                int lane = stage == 5 ? 0 : (seed >> stage) & 1;
                r.Travel(lane);
                Check(r.State == Run.Phase.Fight && r.Route.Last() == r.Stop &&
                    r.Stop == r.Node(stage, lane), "Route recorded");
                while (r.State == Run.Phase.Fight)
                {
                    Check(r.Turn < 40 && r.Hand.Count == 4 && r.Hand.Count + r.DrawPile.Count +
                        r.Discard.Count == r.Deck.Count, "Drawing and discarding conserved cards");
                    if (r.Redraws > 0 && !r.Hand.Any(r.Counter) && !r.Hand.Any(id => r.Damage(id) >= r.Enemy))
                        r.Redraw();
                    int Score(int id) => r.Damage(id) >= r.Enemy ? 1000 :
                        r.Damage(id) * (style == 0 ? 3 : 1) - r.Hurt(id) * (style == 1 ? 3 : 1);
                    int slot = Enumerable.Range(0, 4).OrderByDescending(i => Score(r.Hand[i])).First();
                    r.Play(slot);
                }
                if (r.State == Run.Phase.Lost) break;
                if (r.State == Run.Phase.Won)
                {
                    Check(r.Stage == 6 && r.Route.Count == 6 && r.Stop == 6, "Boss beaten");
                    wins++;
                    break;
                }
                Check(r.State == Run.Phase.Draft && r.Offers.Distinct().Count() == 3, "Draft options");
                r.Pick(r.Hp < 24 ? -1 : r.Offers[seed % 3]);
                if (r.State == Run.Phase.Snack)
                {
                    Check(r.Treats.Distinct().Count() == 2 && !r.Treats.Intersect(r.Snacks).Any(),
                        "New snack choices");
                    if (seed % 4 == 0) r.Upgrade(r.Stage);
                    else r.Eat(r.Treats[seed % 2]);
                }
            }
        }
        return wins;
    }

    static void Main()
    {
        TableChecks.Check();
        Matchups();
        Cards();
        Rewards();
        StateAndSaves();
        Routes();
        Console.WriteLine("Duels, all card previews, rewards, save round-trip, loss and 32 routes passed.");
        int attack = Simulate(0), defense = Simulate(1), mixed = Simulate(2);
        Console.WriteLine($"Wins per 1,000 seeded runs: attack {attack}, defense {defense}, balanced {mixed}.");
        Check(mixed > 0 && mixed < 1000, "Simulation reaches wins and losses");
    }
}
