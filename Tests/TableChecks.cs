using System;
using System.Collections.Generic;

// Drive the shipping screen controller as a table would. Deliberately use
// a long-lived opponent to see a full exchange for every possible reply.
sealed class TableChecks : ITable
{
    Run run;
    readonly HashSet<int> frames = new HashSet<int>();
    readonly HashSet<string> sounds = new HashSet<string>();
    readonly HashSet<string> jokes = new HashSet<string>();
    string dialogue;
    bool saved;

    public static void Check()
    {
        int n = Run.Cards.Length;
        var table = new TableChecks();
        for (int i = 0; i < n; i++)
        for (int other = 0; other < n; other++)
        {
            var r = new Run(33);
            r.Travel(0);
            r.Hand[0] = i;
            r.Threat = other;
            r.Enemy = r.MaxEnemy = 100;
            table.run = r;
            table.frames.Clear();
            table.sounds.Clear();
            table.saved = false;
            var book = new Book(table);
            book.Frame(.016f, 0, 0, false, "Enter");
            book.Frame(.016f, 0, 0, false, "1");
            for (int f = 0; f < 90; f++)
            {
                book.Frame(1f / 60f, -1, -1, false, "");
                if (f == 30 && r.Counter(i)) table.jokes.Add(table.dialogue);
            }
            if (!table.saved || r.Turn != 2 || !table.sounds.Contains("Gag" + i) || table.frames.Count != 7)
                throw new Exception("Incomplete animation, sound or save for " + i + " against " + other);
        }
        if (table.jokes.Count != n * n / 3) throw new Exception("Expected a distinct comeback for each counter.");
        Console.WriteLine("All 324 animated pairings and 108 punchlines passed.");
    }

    public void Image(string name, float x, float y, float w, float h, int columns,
        int rows, int frame, bool flip, float alpha, float rotation)
    {
        if (frame < 0 || frame >= columns * rows) throw new Exception("Invalid frame for " + name);
        if (!flip && name == "Gag" + run.Hand[0]) frames.Add(frame);
    }
    public void Label(string value, float x, float y, float w, float h, int size, string color)
    {
        if (value.StartsWith("\"")) dialogue = value;
    }
    public string Get(string key) => key == "placemat.v1" ? "resume" : "";
    public void Set(string key, string value) { if (key == "placemat.v1") saved = true; }
    public string Encode(Run r) => "save";
    public Run Decode(string json) => run;
    public void Sound(string name, float volume, float pitch) => sounds.Add(name);
    public void Box(float x, float y, float w, float h, string color, float alpha) {}
    public void Music(float volume) {}
    public void Fullscreen() {}
}
