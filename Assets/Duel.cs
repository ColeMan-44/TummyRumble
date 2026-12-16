using System;

public sealed partial class Book
{
    // A rival makes a claim, the player answers, then both doodles collide.
    // State changes only after the impact so preview numbers and poses agree.
    int reply = -1;
    float actionTime, intro;
    bool thump;

    void ResetAction()
    {
        reply = -1;
        actionTime = intro = 0;
        thump = false;
    }

    void BeginThreat()
    {
        ResetAction();
        intro = 1;
        Sfx("Gag" + run.Threat, .91f);
    }

    void Kid(int id, float x, float y, float size, int pose, bool flip = false)
        => table.Image("Kid" + id, x - size / 2, y - size / 2, size, size, 3, 2, pose, flip, 1, 0);

    void Gag(int id, float x, float y, float w, int frame, bool flip = false, float angle = 0)
        => table.Image("Gag" + id, x - w / 2, y - w * .4f, w, w * .8f, 4, 2,
            frame, flip, 1, reduced ? 0 : angle);

    int IdleFrame() => reduced ? 0 : (int)(time * 6) % 7;

    static string CardName(int id) => Run.Cards[id % Run.Cards.Length] + (id >= Run.Cards.Length ? " +" : "");

    // The bars at the bottom of an order slip show the exact exchange, with
    // the card's rules on the ruled paper above them.
    bool Card(int id, float cx, float cy, float scale, int slot = -1, bool upgrade = false)
    {
        bool live = slot >= 0;
        int i = id % Run.Cards.Length, type = i % 3;
        bool legal = (!upgrade || i == id) && reply < 0;
        bool hover = legal && Over(cx, cy, 228 * scale, 282 * scale);
        bool counter = live && run.Counter(id);
        if (hover && !reduced) cy -= live ? 12 : 5;
        if (counter) Draw("Ring0", cx - 126 * scale, cy - 169 * scale, 252 * scale, 87 * scale);
        Draw("Slip" + type, cx - 120 * scale, cy - 149 * scale, 240 * scale, 298 * scale);
        float width = 204 * scale;
        string header = (live ? (slot + 1) + "    " : "") + Types[type] + (counter ? "     ONE-UP!" : "");
        Text(header, cx, cy - 119 * scale, width, (int)(18 * scale), White);
        Gag(i, cx, cy - 55 * scale, 130 * scale, hover ? IdleFrame() : 0);
        Text(CardName(id), cx, cy + 15 * scale, width, (int)(23 * scale));
        Text(Run.Rules[i], cx, cy + 56 * scale, width, (int)(18 * scale), Brown);
        if (live)
        {
            int hurt = run.Hurt(id);
            Text("Deal " + run.Damage(id), cx - 51 * scale, cy + 105 * scale,
                94 * scale, (int)(19 * scale), Blue);
            Text("Take " + hurt, cx + 51 * scale, cy + 105 * scale, 94 * scale,
                (int)(19 * scale), hurt > 0 ? Red : Green);
        }
        else
        {
            string value = "Power " + run.BasePower(id);
            if (upgrade) value += i == id ? "  to  " + run.BasePower(id + Run.Cards.Length) : "  (max)";
            Text(value, cx, cy + 104 * scale, width, (int)(20 * scale), Pens[type]);
        }
        return hover && click;
    }

    static float Clamp(float t) => Math.Min(1, Math.Max(0, t));

    // Rival and reply form a tiny two-line joke. All 108 winning pairs have
    // their own punchline, indexed by the opposing drawing within its family.
    static readonly string[][] Retorts = {
        new[] { "My Bazoonka blasts your fart backwards!", "Bazoonka! Now the chili is confetti!", "My Bazoonka wins band practice!", "My Bazoonka fires beans back into orbit!", "Bazoonka! I popped your rainbow!", "My Bazoonka has a black hole plug!" },
        new[] { "Well, MY elephant wears body armor!", "My elephant has a trunk full of brakes!", "My elephant wears a moon-proof helmet!", "My elephant keeps eight socks in its trunk!", "My elephant's armor is pinch-proof!", "Try lifting my armored elephant!" },
        new[] { "Well, I farted. Armor has holes!", "Your pillows smell like my fart now!", "Snails can't reflect a silent fart!", "One tiny fart. Right in Grandma's purse.", "I farted before you put them in!", "Guess what I did in that cone." },
        new[] { "My T. rex skates faster than smells!", "Roller Rex ate your chili for breakfast!", "My T. rex skates louder than that!", "My T. rex eats beans ON WHEELS!", "Rex skates up rainbows!", "My T. rex skates at light speed!" },
        new[] { "My pillow fort catches confetti!", "My pillow fort has a NO SKATES sign!", "The moon just landed on my pillows!", "My fort has a laundry basket!", "My pillows have pinch-proof cases!", "Cows love landing on pillows!" },
        new[] { "My chili blast melts elephant armor!", "I put chili in your pillowcase!", "My chili fogs up mirrors!", "That purse is full of chili stink!", "My chili goes in through your EARS!", "My hot air blasts your cone into space!" },
        new[] { "My moon squishes tiny smells!", "The moon is a giant antacid!", "No sound on the moon. HA!", "I dropped the moon on Planet Poot!", "I parked the moon on your rainbow!", "My moon is too big to flush!" },
        new[] { "My snail sends the confetti RIGHT BACK!", "My snail makes your skates go backwards!", "My snail bounces the moon back up!", "My mirror makes your socks fight each other!", "My snail made you pinch yourself!", "My snail reflects the tractor beam!" },
        new[] { "My butt trumpet plays louder than a trunk!", "My trumpet blows your stuffing out!", "My trumpet shatters mirrors!", "My trumpet plays Grandma's scary song!", "My trumpet goes straight to your ears!", "My butt trumpet cancels spells!" },
        new[] { "Eight socks soak up your tiny fart!", "My socks smell worse than your chili!", "I stuffed a sock in your trumpet!", "My socks have been in space for YEARS!", "My socks come in EIGHT colors!", "Black holes always lose the other sock!" },
        new[] { "Grandma keeps confetti in her purse!", "Grandma's purse has spare brakes!", "Grandma has room for the moon!", "Grandma packed eight clean socks!", "Grandma packed crab crackers!", "Grandma has a bigger cow in her purse!" },
        new[] { "My space beans float inside your armor!", "My beans make pillows levitate!", "My beans have no reflection!", "Grandma packed my space beans yesterday!", "Space beans teleport past nose plugs!", "My beans grow through traffic cones!" },
        new[] { "My crab pinches its nose AND yours!", "My crab eats chili with both claws!", "My crab pinched your trumpet shut!", "My crab catches beans in midair!", "My crab snips rainbows in half!", "My crab pinches black holes shut!" },
        new[] { "My nose plugs are confetti-proof!", "My plugs stop the wheels!", "My nose plugs fit moon craters!", "My nose plugs defeat ALL gym socks!", "My nose plugs pinch back!", "My nose plugs block the cow beam!" },
        new[] { "My fart paints your armor pink!", "Rainbow fart! Your pillows are tie-dyed!", "My rainbow fart comes out BOTH sides!", "Your purse leaks rainbow stink!", "My fart is so bright you can SEE it!", "I farted a rainbow around the cone!" },
        new[] { "My UFO vacuums up little farts!", "My cow drinks milk after spicy food!", "My cow moos in outer space!", "My UFO stole your whole bean planet!", "My cow munches rainbows!", "My flying cow lassoed that black hole!" },
        new[] { "My cone wizard turns confetti into soup!", "My wizard put a cone on the skate rink!", "My wizard gave the moon a parking ticket!", "My wizard makes your socks disappear!", "My wizard turns crabs into parking cones!", "My wizard says NO PARKING IN THE SKY!" },
        new[] { "My fart swallowed your whole elephant!", "My fart eats pillow forts for breakfast!", "My fart eats mirrors AND reflections!", "My fart is bigger inside than that purse!", "My fart sucked up your nose plugs!", "My fart ate the cone and the wizard!" }
    };

    void Battle()
    {
        float speed = fast ? 2 : 1;
        intro = Math.Max(0, intro - dt * 1.45f * speed);
        bool acting = reply >= 0;
        if (acting) actionTime += dt * speed;
        int enemy = run.Threat, card = acting ? run.Hand[reply] : enemy;
        int id = card % Run.Cards.Length;
        bool counter = acting && run.Counter(card);
        float flight = Clamp((actionTime - .16f) / .62f);
        float impact = Clamp((actionTime - .78f) / .65f);
        bool landed = acting && actionTime >= .78f;
        if (landed && !thump)
        {
            thump = true;
            if (counter) Sfx("Block");
        }

        Text(Run.Stops[run.Stop], 720, 83, 546, 34);
        Text("Turn " + run.Turn, 720, 123, 300, 20, Brown);
        float bounce = reduced ? 0 : (float)Math.Sin(impact * Math.PI);
        int idle = reduced ? 0 : (int)(time * 2.7f) % 2;
        int me = idle, them = 1 - idle;
        if (acting)
        {
            me = landed ? (run.Hurt(card) > 0 ? 4 : 5) : flight < .23f ? 2 : id % 3 == 1 ? 5 : 3;
            them = landed ? 4 : 2;
        }
        else if (intro > 0) them = intro > .7f ? 2 : enemy % 3 == 1 ? 5 : 3;

        Kid(0, 230 - (acting && run.Hurt(card) != 0 ? 22 * bounce : 0), 264, 277, me);
        Kid(run.Stop + 1, 1205 + 29 * bounce, 264 - 11 * bounce, 277, them, true);
        Text("YOU     /     " + run.Gas + " gas", 230, 411, 311, 23, Green);
        Text(Run.Rivals[run.Stop] + "     " + run.Enemy + "/" + run.MaxEnemy, 1205, 411, 335, 23, Red);
        Meter(230, run.Hp, run.MaxHp, Green);
        Meter(1205, run.Enemy, run.MaxEnemy, Red);

        // Speech remains visible while choosing a reply.
        string words = counter ? Retorts[id][enemy / 3] : Run.Lines[id];
        Text("\"" + words + "\"", 720, 177, 710, 31, acting ? Blue : Ink);
        if (!acting)
        {
            float grow = reduced ? 1 : 1 - intro * .36f;
            Gag(enemy, 720, 285, 226 * grow, IdleFrame(), true);
            Text(Types[enemy % 3] + "    /    " + Run.Cards[enemy] + "    /    " + run.Intent + " damage",
                720, 400, 652, 24, Pens[enemy % 3]);
            int answer = (enemy + 1) % 3;
            Text("Reply with " + Types[answer] + " to one-up!", 720, 437, 620, 21, Pens[answer]);
        }
        else
        {
            AnimateReply(id, enemy, flight, impact);
            if (landed)
            {
                Text(run.Hurt(card) == 0 ? "Blocked!" : "-" + run.Hurt(card) + " HP",
                    407, 238 - 27 * bounce, 174, 33, run.Hurt(card) == 0 ? Green : Red);
                Text("-" + run.Damage(card) + " HP", 1012, 236 - 27 * bounce, 180, 37, Red);
            }
            if (counter) Heading("ONEUP", 720, 420, .82f);
            else Text("And another thing!", 720, 416, 481, 25, Blue);
        }

        // Leave space at either end of the hand for the redraw and combo count.
        for (int j = 0; j < run.Hand.Count; j++)
        {
            bool chosen = Card(run.Hand[j], 336 + 256 * j, 610, .988f, j);
            if (reply < 0 && (chosen || key == (j + 1).ToString()))
            {
                reply = j;
                Sfx("Gag" + run.Hand[j] % Run.Cards.Length);
            }
        }
        Icon(22, 132, 572, 83);
        Text("Combo " + run.Combo, 132, 642, 147, 21, Brown);
        Icon(23, 1309, 561, 95, run.Redraws == 0 ? .42f : 1);
        bool available = run.Redraws > 0 && !acting;
        bool redraw = Button("Redraw " + run.Redraws, 1309, 648, 159, 53, available, Brown);
        if (reply < 0 && available && (redraw || Hit(1309, 561, 118, 97) || key == "r"))
        {
            run.Redraw();
            Sfx("Snack", 1.3f);
            Save();
        }
        if (acting && actionTime >= 1.48f)
        {
            run.Play(reply);
            Save();
            ResetAction();
            if (run.State == Run.Phase.Fight) BeginThreat();
            else Sfx(run.State == Run.Phase.Lost ? "Gag2" : "Win");
        }
    }

    void Meter(int center, int health, int maximum, string color)
    {
        table.Box(center - 119, 435, 238, 9, Brown, .18f);
        table.Box(center - 119, 435, 238f * health / maximum, 9, color, 1);
    }

    void AnimateReply(int id, int enemy, float t, float impact)
    {
        float x = 455 + t * 385, y = 293, width = 222, angle = 0;
        float arc = (float)Math.Sin(Math.PI * t);
        float wobble = (float)Math.Sin(Math.PI * 4 * t);
        // Different paths for each invented counter, plus the poses on its sheet.
        switch (id)
        {
            case 0: x -= arc * 64; angle = -arc * 19; break;
            case 1: y -= Math.Abs(wobble) * 28; width += arc * 42; break;
            case 2: y -= 46 * arc; width += 50 * t; break;
            case 3: angle = 11 * wobble; y += 25 * wobble; break;
            case 4: y -= 46 * Math.Abs(wobble); break;
            case 5: angle = -26 * arc; width += 50 * arc; break;
            case 6: x = 837 - 240 * (1 - t); y -= 54 * (1 - t * t); angle = 180 * t; break;
            case 7: x -= arc * 66; angle = -12 * wobble; break;
            case 8: y -= 28 * arc; angle = -25 * arc + 9 * wobble; break;
            case 9: angle = 360 * t; y += 21 * wobble; break;
            case 10: angle = -43 * arc; y -= 64 * arc; break;
            case 11: angle = -270 * t; y -= 59 * arc; break;
            case 12: x += wobble * 32; width += 47 * arc; break;
            case 13: angle = 24 * wobble; width -= 31 * arc; break;
            case 14: y -= 50 * arc; break;
            case 15: y -= 47 * t; x += 27 * wobble; break;
            case 16: angle = 17 * wobble; y -= 37 * arc; break;
            case 17: angle = t * 360; width += 64 * t; break;
        }
        if (reduced) { x = 574; y = 291; width = 218; angle = 0; }
        Gag(enemy, reduced ? 868 : 856 + impact * 111, 291, reduced ? 179 : 178 - 144 * impact,
            IdleFrame(), true, impact * 74);
        Gag(id, x, y, width, reduced ? 0 : 1 + (int)(t * 5.99f), false, angle);
        if (impact > 0 && !reduced)
        {
            for (int i = 0; i < 6; i++)
            {
                double a = i * Math.PI / 3;
                float radius = impact * 130;
                Icon(22, 866 + (float)Math.Cos(a) * radius, 290 + (float)Math.Sin(a) * radius,
                    25 + 59 * (1 - impact), 1 - impact);
            }
        }
    }
}
