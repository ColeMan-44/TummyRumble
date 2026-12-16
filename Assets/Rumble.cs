using UnityEngine;

public class Rumble : MonoBehaviour
{
    const string Ink = "#20182F", Plum = "#39294E", Paper = "#FFF0CA",
        Lime = "#C4F962", Pink = "#FF806C", Blue = "#76DFE8", Gold = "#FFCA50";
    Run run;
    AudioSource sound;
    AudioClip puff, block, snack, win;
    AudioSource music;
    Texture2D fighters, mascots, cards;
    GUIStyle label;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        new GameObject("Tummy Rumble").AddComponent<Rumble>();
    }

    void Awake()
    {
        run = new Run(System.Environment.TickCount);
        if (!Camera.main)
        {
            var cam = gameObject.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Paint(Ink);
        }
        if (!FindObjectOfType<AudioListener>()) gameObject.AddComponent<AudioListener>();
        sound = gameObject.AddComponent<AudioSource>();
        fighters = Resources.Load<Texture2D>("Fighters");
        mascots = Resources.Load<Texture2D>("Mascots");
        cards = Resources.Load<Texture2D>("Cards");
        block = Resources.Load<AudioClip>("Block");
        snack = Resources.Load<AudioClip>("Snack");
        win = Resources.Load<AudioClip>("Win");
        music = gameObject.AddComponent<AudioSource>();
        music.clip = Resources.Load<AudioClip>("LunchRush");
        music.loop = true;
        music.volume = .32f;
        music.Play();
        puff = AudioClip.Create("Prrrt", 11025, 1, 22050, false);
        float[] data = new float[puff.samples];
        float phase = 0;
        for (int i = 0; i < data.Length; i++)
        {
            float t = (float)i / data.Length;
            phase += .027f + .012f*(1-t) + .009f*Mathf.Sin(60*t);
            data[i] = .35f*(1-t)*Mathf.Sin(phase*6)*Mathf.Sin(phase);
        }
        puff.SetData(data, 0);
    }

    static Color Paint(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color color);
        return color;
    }

    void Box(float x, float y, float w, float h, string color)
    {
        GUI.color = Paint(color);
        GUI.DrawTexture(new Rect(x,y,w,h), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void Text(float x, float y, float w, float h, string value, int size, string color = Paper)
    {
        label.fontSize = size;
        label.normal.textColor = Paint(color);
        GUI.Label(new Rect(x,y,w,h), value, label);
    }

    bool Button(float x, float y, float w, float h, string title, string color, bool enabled = true)
    {
        Rect rect = new Rect(x,y,w,h);
        bool hover = enabled && rect.Contains(Event.current.mousePosition);
        Box(x,y+6,w,h,"#110D1E");
        Box(x,y,w,h, enabled ? (hover ? "#FFFFFF" : color) : "#57456B");
        Text(x,y,w,h,title,21,enabled ? Ink : Paper);
        return enabled && GUI.Button(rect, GUIContent.none, GUIStyle.none);
    }

    void OnGUI()
    {
        if (label == null) label = new GUIStyle(GUI.skin.label) {
            alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, wordWrap = true
        };
        float scale = Mathf.Min(Screen.width/1280f, Screen.height/720f);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,
            (Screen.height-720*scale)/2,0), Quaternion.identity, Vector3.one*scale);
        Box(0,0,1280,720,Ink);
        Box(0,0,1280,78,Plum);
        Text(12,0,350,78,"TUMMY RUMBLE",35,Gold);
        Text(440,0,200,78,"HP   " + Mathf.Max(0,run.Hp) + " / 42",23,Pink);
        Text(665,0,215,78,"DECK   " + run.Deck.Count,23,Blue);
        Text(866,0,270,78,"BIGGEST FART   " + run.Best,23,Lime);
        if (Button(1140,14,124,46,music.mute ? "Unmute" : "Mute",Blue))
            sound.mute = music.mute = !music.mute;
        switch (run.State)
        {
            case Run.Phase.Map: Map(); break;
            case Run.Phase.Fight: Fight(); break;
            case Run.Phase.Draft:
                Text(0,125,1280,80,"VICTORY!   Pick a card",45,Lime);
                for (int i = 0; i < 3; i++)
                {
                    int c = run.Offers[i];
                    if (Card(c,310+225*i,260,210,true)) { run.Pick(c); return; }
                }
                if (Button(460,565,360,62,"Skip   /   Heal 12 HP",Pink)) run.Pick(-1);
                break;
            default:
                bool won = run.State == Run.Phase.Won;
                Fighter(580,165,won ? 0 : run.Stop+1);
                Text(0,320,1280,100,won ? "CHAMPION OF THE WIND" : "OUT OF GAS",58,Gold);
                Text(0,430,1280,50,run.Stage + " tables cleared    /    Biggest fart: " + run.Best,26);
                if (Button(500,540,280,66,"New run",Lime)) run = new Run(System.Environment.TickCount);
                break;
        }
    }

    void Map()
    {
        Text(0,106,1280,64,"THE FEAST TRAIL",45,Lime);
        Text(0,174,1280,44,"Choose a stop. Out-fart four rivals to take home the gravy boat.",23);
        for (int i = 0; i < 3; i++)
        {
            int x = 298+i*310;
            Box(x,334,38,6,Plum);
            Box(x,494,38,6,Plum);
            Box(x+16,334,6,165,Plum);
            Box(x+16,414,22,6,Plum);
        }
        for (int i = 0; i < 7; i++)
        {
            int x = 26 + i/2*310, y = i == 6 ? 362 : 282+i%2*160;
            Art(mascots,i+1,x+103,y-42,40);
            bool active = run.Stage == i/2;
            if (Button(x,y,272,110,Run.Stops[i] + "\n" + run.Target(i) + " HP",
                i%2 == 0 ? Gold : Blue,active)) run.Travel(i);
        }
        Text(0,600,1280,56,"STOP  " + (run.Stage+1) + " / 4      •      Blue rivals start mild but burst harder every third turn.",21,Paper);
    }

    void Art(Texture2D sheet, int index, int x, int y, int size)
    {
        int cols = sheet == cards ? 5 : 4;
        float width = 1f / cols;
        float left = index % cols * width;
        float bottom = index < cols ? .5f : 0;
        if (sheet == cards && index % cols == 4) left -= .01f;
        if (sheet != cards && index == 7) { left -= .008f; width += .008f; }
        GUI.DrawTextureWithTexCoords(new Rect(x,y,size,size),sheet,
            new Rect(left,bottom,width,.5f));
    }

    void Fighter(int x, int y, int id)
    {
        Art(fighters,id,x-40,y-60+Mathf.RoundToInt(4*Mathf.Sin(Time.time*4)),200);
    }

    bool Card(int c, int x, int y, int w, bool available)
    {
        string color = c == 1 || c == 4 ? Blue : c == 2 || c == 6 || c == 8 ? Lime : Pink;
        if (Button(x,y,w,205,"",Paper,available)) return true;
        Box(x+6,y+6,w-12,28,color);
        Text(x,y+6,w,28,Run.Costs[c] + " ENERGY",17,Ink);
        Art(cards,c,x+w/2-36,y+35,72);
        Text(x,y+105,w,34,Run.Cards[c],22,available ? Ink : Paper);
        Text(x+4,y+137,w-8,60,Run.Rules[c],18,available ? Ink : Paper);
        return false;
    }

    void Fight()
    {
        Text(0,93,1280,44,Run.Stops[run.Stop].ToUpperInvariant(),28,Gold);
        Fighter(160,161,0);
        Fighter(1000,161,run.Stop+1);
        Text(35,300,370,45,"YOU    /    " + run.Block + " BLOCK",21,Blue);
        Text(840,300,440,45,Run.Rivals[run.Stop] + "    /    " + run.Enemy + " HP",21,Pink);
        Box(450,161,380,116,Plum);
        Text(450,170,380,40,"TURN " + (run.Turn+1) + "   /   INCOMING",19);
        Text(450,210,380,58,run.Intent + " DAMAGE",32,Pink);
        Text(230,345,820,40,run.Log,21);
        Text(15,390,340,60,run.Energy + " ENERGY   /   " + run.Gas + " GAS",22,Lime);
        Text(350,390,580,60,"Click cards to play. Block expires each turn.",19);
        if (Button(1000,390,225,52,"End turn",Gold)) { sound.pitch = .85f;
            sound.PlayOneShot(run.Block >= run.Intent ? block : puff);
            run.EndTurn(); return; }
        int stride = Mathf.Min(220,1240/Mathf.Max(1,run.Hand.Count));
        for (int i = 0; i < run.Hand.Count; i++)
        {
            int c = run.Hand[i];
            if (Card(c,646-run.Hand.Count*stride/2+i*stride,470,stride-12,Run.Costs[c]<=run.Energy))
            {
                int hit = run.Play(i);
                if (hit > 0)
                {
                    sound.pitch = Mathf.Clamp(1.6f-hit*.035f,.55f,1.5f);
                    sound.PlayOneShot(puff);
                    if (run.Enemy <= 0) sound.PlayOneShot(win);
                }
                else
                {
                    sound.pitch = 1;
                    sound.PlayOneShot(c == 1 || c == 4 ? block : snack);
                }
                return;
            }
        }
    }
}
