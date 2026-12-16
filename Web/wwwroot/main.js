const canvas = document.querySelector("canvas");
const ctx = canvas.getContext("2d");
const status = document.querySelector("#status");
const images = new Map();

function artwork(name) {
    if (!images.has(name)) {
        const img = new Image();
        img.src = "./art/" + name + ".png";
        images.set(name, img);
    }
    return images.get(name);
}

function draw(name, x, y, w, h, cols, rows, frame, flip, opacity, rotation) {
    const img = artwork(name);
    if (!img.complete || !img.naturalWidth) return;
    const width = img.naturalWidth / cols, height = img.naturalHeight / rows;
    ctx.save();
    ctx.globalAlpha = opacity;
    ctx.translate(x + w / 2, y + h / 2);
    if (rotation) ctx.rotate(rotation * Math.PI / 180);
    if (flip) ctx.scale(-1, 1);
    ctx.drawImage(img, width * (frame % cols), height * Math.floor(frame / cols),
        width, height, -w / 2, -h / 2, w, h);
    ctx.restore();
}

function text(value, x, y, w, h, size, color) {
    size *= 1.2;
    const lines = value.split("\n");
    ctx.fillStyle = color;
    ctx.textAlign = "center";
    ctx.textBaseline = "middle";
    ctx.font = "bold " + size + "px Placemat, sans-serif";
    const widest = Math.max(...lines.map(line => ctx.measureText(line).width));
    const fit = Math.min(size, size * w / Math.max(1, widest), h / (lines.length * 1.12));
    ctx.font = "bold " + fit + "px Placemat, sans-serif";
    for (let j = 0; j < lines.length; j++)
        ctx.fillText(lines[j], x + w / 2, y + h / 2 + (j - (lines.length - 1) / 2) * fit * 1.12);
}

function fill(x, y, w, h, color, alpha) {
    ctx.fillStyle = color;
    ctx.globalAlpha = alpha;
    ctx.fillRect(x, y, w, h);
    ctx.globalAlpha = 1;
}

// Web Audio may only start in response to a user gesture.
let audio, music, musicVolume = 0;
const sounds = new Map();
async function sound(name) {
    const response = await fetch("./sound/" + name + ".wav");
    if (!response.ok) throw Error("Missing sound " + name);
    return audio.decodeAudioData(await response.arrayBuffer());
}
async function play(name, volume, pitch = 1) {
    if (!audio || (!volume && name !== "Crayons")) return;
    if (!sounds.has(name)) sounds.set(name, sound(name));
    try {
        const source = audio.createBufferSource();
        source.buffer = await sounds.get(name);
        source.playbackRate.value = pitch;
        const gain = audio.createGain();
        if (name === "Crayons") {
            source.loop = true;
            music = gain;
            volume = musicVolume;
        }
        gain.gain.value = volume;
        source.connect(gain).connect(audio.destination);
        source.start();
    } catch (err) {
        console.warn(err);
    }
}
function volume(level) {
    musicVolume = level;
    if (music) music.gain.value = level;
}
function unlockAudio() {
    if (!window.AudioContext) return;
    if (!audio) {
        audio = new AudioContext();
        play("Crayons", musicVolume);
    }
    if (audio.state !== "running") audio.resume();
}
document.addEventListener("visibilitychange", () => {
    if (document.hidden) audio?.suspend();
    else audio?.resume();
});

const session = new Map();
function read(key) {
    if (session.has(key)) return session.get(key);
    try { return localStorage.getItem("TummyRumble." + key) || ""; }
    catch { return ""; }
}
function write(key, value) {
    session.set(key, value);
    try { localStorage.setItem("TummyRumble." + key, value); }
    catch { /* Continue in memory when persistent storage is unavailable. */ }
}

async function fullscreen() {
    try {
        if (document.fullscreenElement) await document.exitFullscreen();
        else await document.documentElement.requestFullscreen();
    } catch { /* Embedded browsers can disallow full screen. */ }
}

function start(frame) {
    let x = -1, y = -1, pointer = null, clicked = false, key = "", touch = false;
    function move(e) {
        if (!e.isPrimary || clicked) return;
        const rect = canvas.getBoundingClientRect();
        x = (e.clientX - rect.left) * canvas.width / rect.width;
        y = (e.clientY - rect.top) * canvas.height / rect.height;
    }
    canvas.onpointerdown = e => {
        if (!e.isPrimary || e.button !== 0) return;
        unlockAudio();
        move(e);
        pointer = e.pointerId;
        canvas.setPointerCapture(pointer);
    };
    canvas.onpointermove = move;
    canvas.onpointerleave = () => { if (!clicked) x = y = -1; };
    canvas.onpointercancel = () => { x = y = -1; pointer = null; };
    canvas.onpointerup = e => {
        if (e.pointerId !== pointer) return;
        move(e);
        pointer = null;
        touch = e.pointerType === "touch";
        clicked = true;
    };
    window.onkeydown = e => {
        if (e.repeat || e.metaKey || e.ctrlKey || e.altKey) return;
        unlockAudio();
        key = e.key === "R" ? "r" : e.key;
    };
    let previous = performance.now();
    function step(now) {
        const delta = Math.min(0.1, (now - previous) * 0.001);
        previous = now;
        frame(delta, x, y, clicked, key);
        if (clicked && touch) x = y = -1;
        clicked = false;
        key = "";
        requestAnimationFrame(step);
    }
    requestAnimationFrame(step);
}

async function main() {
    const { dotnet } = await import("./_framework/dotnet.js");
    const initial = ["Mat", "Logo", "Poster", "Ring0", "NEWRUN", "CONTINUE", "SETTINGS", "HOWTOPLAY"];
    const font = new FontFace("Placemat", "url(./art/PatrickHand.ttf)");
    document.fonts.add(font);
    const [runtime] = await Promise.all([
        dotnet.create(), font.load(),
        ...initial.map(name => artwork(name).decode())
    ]);
    runtime.setModuleImports("table", { draw, text, fill, play, volume, read, write, fullscreen });
    const assembly = runtime.getConfig().mainAssemblyName;
    const { Browser } = await runtime.getAssemblyExports(assembly);
    await runtime.runMain(assembly, []);
    status.hidden = true;
    start(Browser.Frame);
    // Prime the map and animated sheets while the player is at the title screen.
    for (const name of ["Road", "THEMAP", "Ring1", "Ring2", "Ring3"]) artwork(name);
    for (const [prefix, count] of [["Icon", 28], ["Slip", 3], ["Kid", 8], ["Gag", 18]])
        for (let i = 0; i < count; i++) artwork(prefix + i);
}

main().catch(err => {
    console.error(err);
    status.querySelector("p").textContent = location.protocol === "file:"
        ? "Serve this folder over HTTP to play." : "Could not load the game. Please reload.";
});
