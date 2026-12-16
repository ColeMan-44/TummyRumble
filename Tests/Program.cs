using System;
class Checks
{
    static void Check(bool ok) { if (!ok) throw new Exception("Rule failed"); }
    static void Main()
    {
        var r = new Run(1);
        r.Travel(6);
        Check(r.State == Run.Phase.Map);
        r.Travel(0);
        Check(r.Hand.Count == 5);
        r.Hand.Clear();
        r.Hand.AddRange(new[]{2,4,7,0});
        r.Play(0);
        r.Play(0);
        Check(r.Play(0) == 19 && r.Block == 9 && r.Gas == 6);
        Check(r.Play(0) == 0 && r.Hand.Count == 1);
        r.EndTurn();
        Check(r.Hp == 42 && r.Block == 0 && r.Gas == 6 && r.Energy == 3);
        while (r.State == Run.Phase.Fight) r.EndTurn();
        Check(r.State == Run.Phase.Lost);
        int wins = 0;
        for (int seed = 0; seed < 100; seed++)
        {
            r = new Run(seed);
            while (r.State == Run.Phase.Map)
            {
                r.Travel(Math.Min(6,2*r.Stage + ((seed >> r.Stage)&1)));
                Check(r.Gas == 0);
                while (r.State == Run.Phase.Fight)
                {
                    foreach (int c in new[]{8,4,2,9,5,7,3,0,1})
                        while (r.State == Run.Phase.Fight && r.Hand.Contains(c) && Run.Costs[c]<=r.Energy)
                            r.Play(r.Hand.IndexOf(c));
                    r.EndTurn();
                }
                if (r.State == Run.Phase.Draft)
                {
                    Check(r.Offers.Count == 3);
                    r.Pick(r.Offers[0]);
                    Check(r.Deck.Count == 10+r.Stage);
                }
            }
            if (r.State == Run.Phase.Won) wins++;
        }
        Console.WriteLine("Combat checks passed. Wins out of 100: " + wins);
        Check(wins > 0);
    }
}
