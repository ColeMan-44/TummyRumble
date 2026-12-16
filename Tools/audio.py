"""Rebuild the paper diner score and 18 cartoon cues. Python 3, no samples or dependencies."""

from array import array
from math import exp, sin, sqrt, tanh, tau
from pathlib import Path
from random import Random
import sys
from uuid import NAMESPACE_URL, uuid5
import wave


RATE = 22050
OUT = Path(__file__).resolve().parents[1] / "Assets" / "Resources"
RNG = Random(0xC0FFEE)


def seconds(duration):
    return round(duration * RATE)


def tape(length):
    return array("d", [0]) * seconds(length)


def save(name, track, rms):
    # DC blocker, soft limiting and a short zero crossing at both ends.
    dc = 0
    for i, sample in enumerate(track):
        dc += 0.006 * (sample - dc)
        track[i] = (sample - dc) * min(1, i / 40, (len(track) - 1 - i) / 110)
    gain = rms / sqrt(sum(v * v for v in track) / len(track))
    pcm = array('h', (round(30500 * tanh(v * gain)) for v in track))
    if sys.byteorder == "big":
        pcm.byteswap()
    path = OUT / (name + ".wav")
    with wave.open(str(path), "wb") as wav:
        wav.setparams((1, 2, RATE, len(track), "NONE", ""))
        wav.writeframes(pcm.tobytes())
    meta = path.with_suffix(".wav.meta")
    if not meta.exists():
        guid = uuid5(NAMESPACE_URL, "TummyRumble/Resources/" + path.name).hex
        meta.write_text(f"fileFormatVersion: 2\nguid: {guid}\n")


def tone(track, start, length, hz, gain, voice="wood", to=None, vibrato=0):
    """Pitch glide with harmonics and decay chosen for the instrument."""
    offset = seconds(start)
    size = seconds(length)
    bend = (hz if to is None else to) - hz
    attack = {"reed": 0.031, "moo": 0.08, "fizz": 0.026}.get(voice, 0.003)
    phase = 0
    for j in range(min(size, len(track) - offset)):
        t = j / RATE
        u = j / size
        freq = hz + bend * (1 - (1 - u) ** 2) + vibrato * sin(5.8 * tau * t)
        phase += tau / RATE * freq
        a = phase
        env = min(1, t / attack, (1 - u) * 7)
        if voice == "wood":
            v = (sin(a) + 0.34 * sin(3.98 * a) * exp(-23 * t)) * exp(-6 * u)
        elif voice == "reed":
            v = (sin(a) + 0.24 * sin(3 * a) + 0.07 * sin(5 * a)) * (1 - 0.55 * u)
        elif voice == "bass":
            v = (sin(a) + 0.47 * sin(2 * a) + 0.25 * sin(3 * a) * exp(-7 * t)) * exp(-2.5 * u)
        elif voice == "chop":
            v = (sin(a) + 0.36 * sin(2.002 * a) + 0.22 * sin(3 * a)) * exp(-4 * u)
        elif voice == "chime":
            v = (sin(a) + 0.28 * sin(2.76 * a) + 0.2 * sin(4.21 * a)) * exp(-3 * u)
        elif voice == "moo":
            v = (sin(a) + 0.6 * sin(2 * a) + 0.44 * sin(3 * a) + 0.36 * sin(5 * a))
        elif voice == "kazoo":
            v = tanh(2.6 * sin(a) + sin(a * 2) + 0.45 * sin(3 * a))
        elif voice == "fizz":
            # Pulse the air stream at an uneven rate, buzz with pinched harmonics.
            flap = 0.27 + 0.73 * (0.5 + 0.5 * sin(t * tau * 24 + sin(t * 41) * 0.85)) ** 2
            air = RNG.uniform(-0.17, 0.17)
            v = flap * (tanh(1.8 * sin(a) + 0.68 * sin(a * 2)) + 0.72 * sin(a * 3) + air)
        else:
            v = sin(a)
        track[offset + j] += env * gain * v


def brush(track, start, length, gain, softness=0.4, reverse=False):
    """Filtered noise, from a soft thump to rattling crayon crumbs."""
    offset = seconds(start)
    size = seconds(length)
    sample = 0
    for j in range(min(size, len(track) - offset)):
        u = j / size
        sample += (RNG.uniform(-1, 1) - sample) * softness
        level = min(1, j / 35, (size - j) / 70) * exp(-4 * (1 - u if reverse else u))
        track[offset + j] += level * gain * sample


def cues():
    # Bazoonka. Party horn, then a little shower of falling confetti.
    a = tape(0.69)
    tone(a, 0, 0.31, 189, 0.76, "kazoo", 459, 14)
    tone(a, 0.16, 0.34, 378, 0.4, "kazoo", 271, 11)
    for n in range(7):
        brush(a, 0.23 + n * 0.057, 0.09, 0.54, 0.94)
    yield a

    # Armored Elephant. Stomps, trumpet and a little metal rattle.
    a = tape(0.85)
    for t in (0, 0.155):
        tone(a, t, 0.19, 132, 1.1, "bass", 53)
        tone(a, t + 0.07, 0.26, 597, 0.38, "chime")
    tone(a, 0.24, 0.23, 181, 0.48, "kazoo", 402, 10)
    tone(a, 0.43, 0.4, 398, 0.5, "kazoo", 147, 13)
    yield a

    # Tiny Fart. A nervous second squeak.
    a = tape(0.44)
    tone(a, 0.01, 0.21, 178, 0.73, "fizz", 96, 12)
    tone(a, 0.29, 0.12, 227, 0.6, "fizz", 286, 23)
    yield a

    # Roller Rex. The wheels speed up, brakes squeal.
    a = tape(0.74)
    for n in range(7):
        t = 0.115 * n - 0.007 * n * n
        tone(a, t, 0.11, 147 + n * 25, 0.89)
        brush(a, t, 0.08, 0.34)
    tone(a, 0.46, 0.25, 793, 0.28, "reed", 368, 47)
    brush(a, 0.47, 0.27, 0.6, 0.96)
    yield a

    # Pillow Fort. Pillows land in increasing size.
    a = tape(0.75)
    for n in range(3):
        t = n * 0.21
        brush(a, t, 0.14, 0.84, 0.12, True)
        tone(a, t + 0.11, 0.19, 219 - 43 * n, 0.87, "bass", 67)
        brush(a, t + 0.11, 0.19, 1.2, 0.17)
    yield a

    # Chili Blast. Hot fizz and whistling steam.
    a = tape(0.76)
    brush(a, 0, 0.35, 1.2, 1, True)
    tone(a, 0, 0.31, 453, 0.29, "reed", 951)
    tone(a, 0.29, 0.44, 132, 0.89, "fizz", 87, 8)
    brush(a, 0.34, 0.41, 1.06, 0.8)
    yield a

    # Moon Slam. Falling whistle, bass drop, aftershock.
    a = tape(0.89)
    tone(a, 0, 0.44, 845, 0.34, "whistle", 87)
    tone(a, 0.39, 0.43, 105, 1.2, "bass", 50)
    brush(a, 0.41, 0.32, 1.28, 0.39)
    tone(a, 0.65, 0.24, 189, 0.5, "bass", 53)
    yield a

    # Mirror Snail. Reversed and reflected notes.
    a = tape(0.83)
    for t, hz in enumerate((490, 734, 981)):
        tone(a, 0.085 * t, 0.31, hz, 0.65, "chime")
    a.reverse()
    for t, hz in enumerate((490, 734, 981)):
        tone(a, 0.083 * t, 0.37, hz, 0.95, "chime")
    yield a

    # Butt Trumpet. An admirably sincere salute.
    a = tape(0.88)
    for t, pitch in enumerate((146, 184, 220, 289)):
        tone(a, 0.158 * t, 0.15 if t < 3 else 0.4, pitch, 0.89, "fizz",
             pitch - (6 if t < 3 else 91), 6)
    yield a

    # Socktopus. Suction cups.
    a = tape(0.63)
    for t, pitch in enumerate((257, 345, 274, 401, 288)):
        tone(a, t * 0.11, 0.115, pitch, 0.71, "bubble", pitch * 2.6)
        brush(a, t * 0.11, 0.06, 0.51)
    yield a

    # Grandma's Purse. Zip and three coins.
    a = tape(0.81)
    for i in range(15):
        brush(a, i * 0.015, 0.027, 1.2, 0.75)
    for i, hz in enumerate((783, 984, 1174)):
        tone(a, 0.24 + i * 0.12, 0.32, hz, 0.37, "chime")
    yield a

    # Space Beans. Bleep, bloop, and a laser raspberry.
    a = tape(0.81)
    for i, hz in enumerate((330, 784, 659, 880)):
        tone(a, 0.08 * i, 0.14, hz, 0.32, "sine", hz * 1.3)
    tone(a, 0.33, 0.45, 257, 0.66, "fizz", 81, 19)
    yield a

    # Super Crab. Pairs of snapping claws.
    a = tape(0.57)
    for t in (0, 0.076, 0.298, 0.372):
        tone(a, t, 0.15, 344, 0.78, "wood", 212)
        tone(a, t + 0.01, 0.14, 732, 0.4, "wood")
        brush(a, t + 0.01, 0.06, 0.78)
    yield a

    # Nose Plugs. Sniff and two muffled corks.
    a = tape(0.59)
    brush(a, 0, 0.224, 1.1, 0.35, True)
    for t, hz in ((0.218, 465), (0.391, 347)):
        tone(a, t, 0.149, hz, 0.41, "bubble", 118)
    yield a

    # Rainbow Stink. Bubbly arpeggio.
    a = tape(0.87)
    for i, hz in enumerate((130, 165, 196, 246, 294, 392)):
        tone(a, 0.12 * i, 0.152, hz, 0.68, "fizz", hz * 0.85)
        tone(a, 0.12 * i, 0.266, hz * 3, 0.23, "chime")
    yield a

    # UFO Cow. Tractor beam and a reluctant moo.
    a = tape(0.9)
    tone(a, 0, 0.64, 485, 0.28, "whistle", 734, 84)
    tone(a, 0.22, 0.66, 163, 0.6, "moo", 92, 4)
    yield a

    # Cone Wizard. Sparkling zigzag.
    a = tape(0.86)
    for n, hz in enumerate((392, 493, 659, 587, 783, 987, 880, 1174)):
        tone(a, n * 0.072, 0.34, hz, 0.45, "chime")
    brush(a, 0, 0.53, 0.35, 0.65, True)
    yield a

    # Black Hole Fart. Imploding raspberry, then a tiny pop.
    a = tape(0.9)
    brush(a, 0, 0.43, 1, 0.53, True)
    tone(a, 0, 0.7, 280, 0.76, "fizz", 51, 17)
    tone(a, 0.371, 0.34, 147, 0.66, "bass", 49)
    tone(a, 0.768, 0.11, 215, 0.49, "bubble", 520)
    yield a


# "Extra Scribbles" in F major. The first two pitches are the bass steps.
CHORDS = {
    "F6": (41, 36, 53, 57, 60, 62),
    "D7": (38, 45, 54, 57, 60, 62),
    "Gm": (43, 38, 53, 55, 58, 62),
    "C7": (36, 43, 52, 55, 58, 60),
    "Am": (45, 40, 52, 55, 57, 60),
    "Bb": (34, 41, 53, 55, 58, 62),
    "Eb": (39, 46, 51, 55, 58, 61),
    "G7": (43, 38, 53, 55, 59, 62),
    "Fm": (41, 36, 53, 56, 60, 62),
}
# Pairs group swung eighths. A zero leaves room for the next phrase.
A = [
    ("F6", 69, 72,  0, 69, 67, 65, 0, 0),
    ("D7", 66,  0, 62,  0,  0,  0, 0, 0),
    ("Gm", 67, 70,  0, 67, 65, 62, 0, 0),
    ("C7", 60,  0,  0, 62, 64,  0, 0, 0),
    ("Am", 64, 67,  0, 69, 72,  0, 0, 0),
    ("D7", 74,  0, 72, 69, 66,  0, 0, 0),
    ("Gm", 67,  0,  0, 62, 65,  0, 0, 0),
    ("C7", 64,  0,  0,  0,  0,  0, 0, 0),
]
B = [
    ("Bb", 62,  0,  0, 65, 67,  0, 70, 0),
    ("Eb", 67,  0, 63,  0,  0,  0,  0, 0),
    ("F6", 60,  0,  0, 62, 65,  0, 69, 0),
    ("Fm", 68,  0, 65,  0,  0,  0,  0, 0),
    ("Am", 69,  0, 72,  0, 71, 69, 67, 0),
    ("D7", 66,  0,  0,  0,  0,  0,  0, 0),
    ("G7", 67,  0,  0, 65, 62,  0, 59, 0),
    ("C7", 60,  0,  0,  0,  0,  0,  0, 0),
]
CODA = [
    ("Gm", 67, 70, 69, 67, 65, 0,  0,  0),
    ("C7", 64,  0, 60,  0,  0, 0, 62, 64),
    ("F6", 65,  0,  0,  0, 60, 0, 65,  0),
    ("C7",  0,  0,  0,  0,  0, 0,  0,  0),
]


def pitch(note):
    return 440 * 2 ** ((note - 69) / 12)


def music():
    beat = 60 / 125
    score = A + A[:4] + CODA + B + A[:4] + CODA
    song = tape(len(score) * 4 * beat)
    for bar, (chord, *melody) in enumerate(score):
        start = bar * beat * 4
        root, fifth, *harmony = CHORDS[chord]
        section = bar // 8
        for q in range(4):
            t = start + q * beat
            if q % 2 == 0:
                note = root if q == 0 else fifth
                tone(song, t, 0.54, pitch(note), 0.43, "bass")
                brush(song, t, 0.078, 0.13, 0.24)
            else:
                # Slightly strummed offbeats. Leave the phrase endings open.
                if q == 1 or bar % 4 != 3:
                    for j, key in enumerate(harmony):
                        tone(song, t + j * 0.009, 0.27, pitch(key), 0.093, "chop")
                    brush(song, t, 0.135, 0.095, 0.75)
                if section != 2:
                    tone(song, t, 0.095, 366, 0.091, "wood")
            if bar % 8 != 7:
                brush(song, t + 0.615 * beat, 0.065, 0.066, 0.85)
        if bar % 4 == 3:
            # Pass a little wooden clack back across the table.
            for n, key in enumerate((47, 54, 60)):
                tone(song, start + (2.025 + n * 0.35) * beat, 0.22, pitch(key), 0.13)
        for step, note in enumerate(melody):
            if not note:
                continue
            t = start + (step // 2 + (step % 2) * 0.615) * beat
            short = step == 7 or melody[step + 1]
            if section in (0, 2) or (section == 3 and bar % 2):
                duration = (0.148 if step % 2 else 0.212) if short else 0.364
                tone(song, t, duration, pitch(note) - 9, 0.178, "reed", pitch(note), 2)
            else:
                tone(song, t, 0.47, pitch(note), 0.31, "wood")
            if section == 3 and step == 0:
                tone(song, t, 0.26, pitch(note + 12), 0.073, "wood")
        if bar in (1, 9, 17, 19, 21, 25):
            for n, note in enumerate(harmony[-2:]):
                tone(song, start + beat * (2 + 0.615 * n), 0.43, pitch(note + 12), 0.14)
    # Tiny room reflections, including the tail of the last measure on wrap.
    for delay, level in ((0.032, 0.095), (0.077, 0.067)):
        length = seconds(delay)
        copy = song[-length:] + song[:-length]
        for j, value in enumerate(copy):
            song[j] += value * level
    return song


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    for number, effect in enumerate(cues()):
        save("Gag" + str(number), effect, 0.207)
    save("Crayons", music(), 0.138)
