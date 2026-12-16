using System;

// The same placemat is drawn by Unity and the small browser player. Coordinates
// refer to the page, regardless of how the host scales or letterboxes it.
public interface ITable
{
    void Image(string name, float x, float y, float w, float h, int columns, int rows,
        int frame, bool flip, float alpha, float rotation);
    void Label(string value, float x, float y, float w, float h, int size, string color);
    void Box(float x, float y, float w, float h, string color, float alpha);
    void Sound(string name, float volume, float pitch);
    void Music(float volume);
    string Get(string key);
    void Set(string key, string value);
    string Encode(Run run);
    Run Decode(string json);
    void Fullscreen();
}

public sealed partial class Book
{
    const string Ink = "#272939", Blue = "#22539e", Red = "#bc302b", Green = "#247031",
        Yellow = "#ffc234", Paper = "#fff7df", Brown = "#80553c", White = "#ffffff";
    static readonly string[] Types = { "BONK", "FORT", "FART" };
    static readonly string[] Pens = { Red, Blue, Green };
    static readonly int[] TreatIcons = { 19, 21, 25, 26, 27, 13 };
    const string SaveKey = "placemat.v1";

    enum Page { Title, Game, Pause, Help, Options, Deck, Upgrade, Replace }
    Page page, back;
    readonly ITable table;
    Run run;
    float mx, my, time, dt;
    string key;
    bool click, reduced, fast;
    int music, volume, wins, record, deckPage, nextSeed;
    string note = "";

    public Book(ITable table)
    {
        this.table = table;
        music = Read("music", 4);
        volume = Read("effects", 8);
        reduced = Read("still") == 1;
        fast = Read("fast") == 1;
        wins = Read("wins");
        record = Read("record");
        table.Music(music * .09f);
        string json = table.Get(SaveKey);
        if (!string.IsNullOrEmpty(json))
        {
            try { run = table.Decode(json); }
            catch (Exception) { note = "Couldn't open that saved game."; }
        }
    }

    int Read(string keyName, int fallback = 0)
    {
        return int.TryParse(table.Get(keyName), out int result) ? result : fallback;
    }

    bool Finished => run != null && (run.State == Run.Phase.Lost || run.State == Run.Phase.Won);
    bool CanContinue => run != null && !Finished;

    void Save()
    {
        if (run.Best > record)
        {
            record = run.Best;
            table.Set("record", record.ToString());
        }
        if (run.State == Run.Phase.Won) table.Set("wins", (++wins).ToString());
        table.Set(SaveKey, Finished ? "" : table.Encode(run));
    }

    void Draw(string name, float x, float y, float w, float h, float alpha = 1, float angle = 0)
        => table.Image(name, x, y, w, h, 1, 1, 0, false, alpha, angle);

    void Icon(int id, float cx, float cy, float w, float alpha = 1)
        => Draw("Icon" + id, cx - w / 2, cy - .4f * w, w, .8f * w, alpha);

    void Text(string value, float cx, float cy, float w, int size, string color = Ink)
        => table.Label(value, cx - w / 2, cy - 40, w, 80, size, color);

    void Heading(string name, int cx = 720, int cy = 118, float scale = 1)
    {
        float width = (name.Length * 40 + 67) * scale;
        Draw(name, cx - width / 2, cy - 40 * scale, width, 80 * scale);
    }

    void Sfx(string name, float pitch = 1) { if (volume > 0) table.Sound(name, volume * .1f, pitch); }

    bool Over(float cx, float cy, float w, float h)
        => Math.Abs(mx - cx) < w / 2 && Math.Abs(my - cy) < h / 2;

    bool Hit(float cx, float cy, float w, float h)
    {
        if (!click || !Over(cx, cy, w, h)) return false;
        click = false;
        return true;
    }

    bool Button(string name, float cx, float cy, float width = 210, float height = 65,
        bool yellow = false, string color = Ink)
    {
        bool hover = Over(cx, cy, width, height);
        if (hover || yellow)
            Draw("Ring0", cx - width * .55f, cy - height * .58f, width * 1.1f, height * 1.16f);
        Text(name, cx, cy, width * .86f, (int)Math.Min(28, height * .397f), hover || yellow ? Ink : color);
        return Hit(cx, cy, width, height);
    }

    void Navigate(Page to)
    {
        click = false;
        key = "";
        page = to;
        Sfx("Block", 1.28f);
    }

    void StartRun(int seed)
    {
        nextSeed = seed;
        if (CanContinue && page == Page.Title) { Navigate(Page.Replace); return; }
        run = new Run(seed);
        ResetAction();
        Save();
        note = "";
        Navigate(Page.Game);
    }

    public void Frame(float elapsed, float pointerX, float pointerY, bool clicked, string pressed)
    {
        dt = Math.Min(.1f, Math.Max(0, elapsed));
        time += dt;
        mx = pointerX;
        my = pointerY;
        click = clicked;
        key = pressed;
        if (key == "Escape")
        {
            switch (page)
            {
                case Page.Game: Navigate(Finished ? Page.Title : Page.Pause); break;
                case Page.Pause:
                case Page.Upgrade: Navigate(Page.Game); break;
                case Page.Replace: Navigate(Page.Title); break;
                case Page.Title: break;
                default: Navigate(back); break;
            }
        }
        Draw("Mat", 0, 0, 1440, 810);
        switch (page)
        {
            case Page.Title: Title(); break;
            case Page.Game: Game(); break;
            case Page.Pause: Pause(); break;
            case Page.Help: Help(); break;
            case Page.Options: Options(); break;
            case Page.Deck:
            case Page.Upgrade: Deck(); break;
            case Page.Replace:
                Heading("NEWRUN");
                Icon(23, 720, 293, 203);
                Text("Erase the run at stop " + (run.Stage + 1) + " and start over?", 720, 445, 960, 35);
                if (Button("Keep playing", 530, 578, 300, 83, true)) Navigate(Page.Game);
                if (Button("Erase & restart", 920, 578, 300, 83, false, Red)) StartRun(nextSeed);
                break;
        }
    }

    void Title()
    {
        bool resume = CanContinue;
        Draw("Logo", 93, resume ? 59 : 85, 620, 302);
        Draw("Poster", 660, 78 + Wave(6, 2.2f), 710, 620);
        int y = resume ? 405 : 451;
        if (MenuLink(resume ? "CONTINUE" : "NEWRUN", y, true) || key == "Enter")
        {
            if (resume) Navigate(Page.Game);
            else StartRun(Guid.NewGuid().GetHashCode() & 0x7fffffff);
            return;
        }
        if (resume && MenuLink("NEWRUN", 494)) StartRun(Guid.NewGuid().GetHashCode() & 0x7fffffff);
        if (MenuLink("HOWTOPLAY", resume ? 567 : 562)) { back = Page.Title; Navigate(Page.Help); }
        if (MenuLink("SETTINGS", resume ? 642 : 647)) { back = Page.Title; Navigate(Page.Options); }
        Text(note != "" ? note : "Wins  " + wins + "     /     Biggest fart  " + record,
            371, 724, 560, 20, Brown);
        if (Button("Daily dare", 1140, 721, 206, 56, false, Blue))
            StartRun(int.Parse(DateTime.UtcNow.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture)));
    }

    bool MenuLink(string name, int cy, bool first = false)
    {
        bool hover = Over(372, cy, 394, first ? 90 : 69);
        if (first || hover) Draw(first ? "Ring0" : "Ring2", 160, cy - 51, 424, 102);
        Heading(name, 372, cy, first ? .95f : .72f);
        return hover && click;
    }

    float Wave(float strength, float speed) => reduced ? 0 : strength * (float)Math.Sin(time * speed);

    void Pause()
    {
        Heading("PAUSED");
        Text("Your run saves after every move.", 720, 205, 700, 23, Brown);
        Kid(0, 310, 415, 352, 5);
        Kid(run.Stop + 1, 1130, 415, 352, 1, true);
        if (Button("Resume", 720, 300, 318, 80, true) || key == "Enter") Navigate(Page.Game);
        if (Button("Your deck", 720, 390, 310)) OpenDeck(Page.Pause);
        if (Button("How to play", 720, 470, 310)) { back = Page.Pause; Navigate(Page.Help); }
        if (Button("Settings", 720, 550, 310)) { back = Page.Pause; Navigate(Page.Options); }
        if (Button("Save & quit to title", 720, 650, 350, 70, false, Red)) Navigate(Page.Title);
    }

    void Options()
    {
        Heading("SETTINGS");
        Slider("Music", 247, ref music, "music");
        Slider("Sound effects", 331, ref volume, "effects");
        Toggle("Reduced motion", 418, ref reduced, "still");
        Toggle("Fast battles", 501, ref fast, "fast");
        if (Button("Toggle fullscreen", 720, 589, 350, 70, false, Blue)) table.Fullscreen();
        if (Button("Done", 720, 697, 240, 73, true)) Navigate(back);
    }

    void Toggle(string name, int y, ref bool value, string field)
    {
        Text(name, 475, y, 355, 30);
        if (Button(value ? "On" : "Off", 913, y, 162, 66, true))
        {
            value = !value;
            table.Set(field, value ? "1" : "0");
            Sfx("Snack");
        }
    }

    void Slider(string name, int y, ref int value, string field)
    {
        Text(name, 475, y, 340, 30);
        int delta = 0;
        if (Button("-", 686, y, 68, 66, true)) delta--;
        if (Button("+", 1140, y, 68, 66, true)) delta++;
        for (int i = 0; i < 10; i++)
            table.Box(748 + i * 34, y - 15, 27, 30, i < value ? Blue : Brown, i < value ? 1f : .22f);
        if (Hit(913, y, 340, 64)) delta = Math.Max(1, Math.Min(10, (int)((mx - 743) / 34) + 1)) - value;
        if (delta == 0) return;
        value = Math.Min(10, Math.Max(0, value + delta));
        table.Set(field, value.ToString());
        table.Music(music * .09f);
        Sfx("Snack");
    }

    void Help()
    {
        Heading("HOWTOPLAY", 720, 100);
        Text("Get the last word at six lunch tables. Pick one reply each turn.", 720, 176, 1150, 29);
        for (int i = 0; i < 3; i++)
        {
            int x = 320 + i * 400;
            Gag(i, x, 294, 215, IdleFrame());
            Text(Types[i] + " beats " + Types[(i + 2) % 3], x, 402, 355, 28, Pens[i]);
        }
        Text("One-up their drawing to hit harder and block. Chain one-ups for extra block.", 720, 483, 1260, 26);
        Text("Gas powers your farts until the fight ends. Knockouts stop the return hit.", 720, 530, 1200, 25);
        Text("Tap a card or press 1-4. R redraws. Esc pauses. Your HP carries between fights.", 720, 585, 1260, 23, Brown);
        Text("Daily dare gives everyone the same starting seed each day (UTC).", 720, 629, 1140, 21, Blue);
        if (Button("Got it!", 720, 702, 265, 74, true)) Navigate(back);
    }

    void Game()
    {
        if (Finished) { Finale(); return; }
        if (Button("Menu", 1291, 86, 147, 58, false, Blue)) { Navigate(Page.Pause); return; }
        if (Button("Deck (" + run.Deck.Count + ")", 1123, 86, 156, 58, false, Blue))
        {
            OpenDeck(Page.Game);
            return;
        }
        Icon(18, 98, 84, 65);
        Text(run.Hp + " / " + run.MaxHp, 193, 87, 122, 27, Red);
        for (int i = 0; i < run.Snacks.Count; i++) Icon(TreatIcons[run.Snacks[i]], 310 + i * 75, 84, 69);
        switch (run.State)
        {
            case Run.Phase.Map: Map(); break;
            case Run.Phase.Fight: Battle(); break;
            case Run.Phase.Draft: Draft(); break;
            case Run.Phase.Snack: Snacks(); break;
        }
    }

    void Map()
    {
        Heading("THEMAP", 720, 92);
        Text("Circle a stop   /   " + (run.Stage + 1) + " of 6", 720, 166, 730, 26, Brown);
        Draw("Road", 55, 177, 1330, 488);
        for (int stage = 0; stage < 6; stage++)
        for (int lane = 0; lane < (stage == 5 ? 1 : 2); lane++)
        {
            int node = run.Node(stage, lane);
            int x = 167 + stage * 219, y = stage == 5 ? 412 : 303 + lane * 218;
            bool active = stage == run.Stage;
            bool won = stage < run.Stage && run.Route[stage] == node;
            bool hidden = stage > run.Stage && stage >= 3 && stage < 5;
            bool hover = active && Over(x, y, 203, 163);
            if (active || won)
                Draw(hover ? "Ring0" : won ? "Ring3" : "Ring1", x - 112, y - 96, 224, 192);
            if (!hidden)
            {
                Icon(node + 10, x, y - 19 + (active ? Wave(4, 5) : 0),
                    hover ? 131 : 111, active || won || stage == 5 ? 1 : .46f);
                Text(Run.Stops[node], x, y + 39, 185, 20, active ? Ink : won ? Green : Brown);
            }
            else Text("?", x, y, 60, 55, Brown);
            if (won) Text("WON!", x, y + 88, 160, 19, Green);
            if (active && (Hit(x, y, 203, 163) || key == (lane + 1).ToString()))
            {
                run.Travel(lane);
                Save();
                BeginThreat();
                return;
            }
        }
        Text("Next rival    " + Run.Targets[run.Stage] + " HP", 370, 706, 480, 24, Blue);
        Text("Seed    " + run.Seed, 1056, 706, 476, 22, Brown);
    }

    void Draft()
    {
        Heading("PICKONE", 720, 96);
        Text("You beat " + Run.Rivals[run.Stop] + "!   Healed up to " + Run.WinHeal + " HP.",
            720, 179, 930, 28, Green);
        Text("Add a new drawing to your deck.", 720, 229, 920, 24);
        for (int i = 0; i < 3; i++)
        {
            int id = run.Offers[i];
            if (Card(id, 366 + 354 * i, 444, 1.19f) || key == (i + 1).ToString())
            {
                run.Pick(id);
                Reward();
                return;
            }
        }
        if (Button("Skip & heal " + Run.SkipHeal + " HP", 720, 690, 347, 70, true))
        {
            run.Pick(-1);
            Reward();
        }
    }

    void Reward()
    {
        Save();
        Sfx("Snack");
    }

    void Snacks()
    {
        Heading("SNACKTIME", 720, 97);
        Text("Pick a snack for the rest of the run, or upgrade one card.", 720, 195, 1120, 27);
        for (int i = 0; i < 2; i++)
        {
            int id = run.Treats[i], x = 427 + 586 * i;
            bool hover = Over(x, 415, 520, 330);
            Icon(TreatIcons[id], x, 350, hover ? 252 : 222);
            Text(Run.Items[id], x, 493, 474, 32, Blue);
            Text(Run.Effects[id], x, 546, 536, 23);
            if (Hit(x, 415, 520, 330) || key == (i + 1).ToString())
            {
                run.Eat(id);
                Reward();
                return;
            }
        }
        if (Button("Upgrade a card  (+" + Run.UpgradeBoost + ")", 720, 674, 408, 77, true))
        {
            deckPage = 0;
            Navigate(Page.Upgrade);
        }
    }

    void OpenDeck(Page origin)
    {
        deckPage = 0;
        back = origin;
        Navigate(Page.Deck);
    }

    void Deck()
    {
        bool upgrade = page == Page.Upgrade;
        Heading("YOURDECK", 720, 93, .88f);
        if (Button("Back", 1284, 89, 146, 56, false, Blue))
        {
            Navigate(upgrade ? Page.Game : back);
            return;
        }
        if (upgrade)
            Text("Pick one drawing for +" + Run.UpgradeBoost + " damage. Cards marked + are already upgraded.",
                720, 156, 1210, 23, Blue);
        else if (run.Snacks.Count == 0) Text("Base damage before combos, gas and snacks.", 720, 154, 980, 22, Brown);
        else for (int i = 0; i < run.Snacks.Count; i++)
        {
            int id = run.Snacks[i], x = run.Snacks.Count == 1 ? 720 : 387 + i * 666;
            Icon(TreatIcons[id], x - 278, 150, 65);
            Text(Run.Effects[id], x + 22, 152, 515, 20, Brown);
        }
        const int count = 10;
        int pages = (run.Deck.Count + count - 1) / count;
        for (int i = 0; i < count && i + deckPage * count < run.Deck.Count; i++)
        {
            int index = deckPage * count + i, id = run.Deck[index];
            if (Card(id, 243 + i % 5 * 239, 310 + i / 5 * 247, .839f, -1, upgrade)
                && upgrade && id < Run.Cards.Length)
            {
                run.Upgrade(index);
                Reward();
                page = Page.Game;
                return;
            }
        }
        Text("Page " + (deckPage + 1) + " / " + pages, 720, 719, 276, 22);
        if (deckPage > 0 && Button("Previous", 461, 716, 196, 57, false, Blue)) deckPage--;
        if (deckPage + 1 < pages && Button("Next", 971, 716, 196, 57, false, Blue)) deckPage++;
    }

    void Finale()
    {
        bool won = run.State == Run.Phase.Won;
        Heading(won ? "YOUWIN" : "OHNO", 720, 123, 1.4f);
        Text(won ? "Uncle Thunder demands a rematch!" : Run.Rivals[run.Stop] + " got the last word.",
            720, 218, 1260, 32);
        Kid(0, 299, 397, 332, won ? 3 : 4);
        Kid(run.Stop + 1, 1135, 397, 332, won ? 4 : 3, true);
        Text(run.Stage + " / 6 tables cleared", 720, 318, 526, 34, Blue);
        Text("One-ups     " + run.OneUps, 720, 391, 478, 29);
        Text("Biggest fart     " + run.Best, 720, 446, 478, 29, Green);
        for (int i = 0; i < run.Route.Count; i++)
            Icon(run.Route[i] + 10, 720 + (i - (run.Route.Count - 1) * .5f) * 95, 547, 83);
        if (Button("Same seed", 382, 683, 246, 75, false, Blue)) StartRun(run.Seed);
        if (Button("New run", 720, 683, 270, 80, true)) StartRun(Guid.NewGuid().GetHashCode() & 0x7fffffff);
        if (Button("Main menu", 1058, 683, 246, 75, false, Blue)) Navigate(Page.Title);
    }
}
