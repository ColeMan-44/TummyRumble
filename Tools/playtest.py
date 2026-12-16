"""Exercise a published site or a served single HTML game via Python Playwright.

Pass a local URL and optional --screenshots DIR. Uses system Chromium if present.
"""
import argparse
import re
import shutil
from datetime import datetime, timezone
from pathlib import Path

from playwright.sync_api import sync_playwright

# Observe the actual rendered previews. Use only UI clicks and keys to change state.
CAPTURE = """
const ctx = CanvasRenderingContext2D.prototype;
const draw = ctx.drawImage, label = ctx.fillText;
window.labels = [];
ctx.drawImage = function (...args) {
    if (args.at(-2) === 1440 && args.at(-1) === 810) window.labels = [];
    return draw.apply(this, args);
};
ctx.fillText = function (...args) {
    window.labels.push(args[0]);
    return label.apply(this, args);
};
"""
SAVE = "localStorage.getItem('TummyRumble.placemat.v1')"


def play(page, url, screenshots):
    page.add_init_script(CAPTURE)
    page.clock.set_fixed_time(datetime(2026, 1, 5, 12, tzinfo=timezone.utc))
    page.goto(url)
    page.set_default_timeout(10000)

    def wait(text):
        page.wait_for_function("s => labels.some(t => t.includes(s))", arg=text)

    def tap(x, y):
        page.mouse.click(x, y)
        # Button actions are consumed at the next frame, then drawn on the following one.
        page.evaluate("new Promise(done => requestAnimationFrame(() => requestAnimationFrame(() => done())))")

    def save():
        return page.evaluate(f"JSON.parse({SAVE} || 'null')")

    def shot(name):
        if screenshots:
            screenshots.mkdir(parents=True, exist_ok=True)
            page.screenshot(path=screenshots / f"tr-{name}.png")

    wait("Daily dare")
    tap(372, 562)
    wait("Got it!")
    tap(720, 702)
    wait("Daily dare")
    tap(372, 647)
    wait("Fast battles")
    tap(913, 501)
    page.wait_for_function("localStorage.getItem('TummyRumble.fast') === '1'")
    tap(720, 697)
    wait("Daily dare")
    tap(372, 451)
    wait("Circle a stop")
    tap(1123, 86)
    wait("Page 1 / 1")
    tap(1284, 89)
    wait("Circle a stop")
    tap(167, 303)
    wait("Reply with")
    page.keyboard.press("r")
    wait("Redraw 0")
    normal = save()
    assert len(normal["Hand"]) == 4
    page.keyboard.press("Escape")
    wait("Save & quit")
    tap(720, 650)
    wait("Daily dare")
    page.reload()
    wait("Daily dare")
    page.keyboard.press("Enter")
    wait("Reply with")
    assert save() == normal, "Continuing changed the saved hand"
    page.keyboard.press("Escape")
    wait("Save & quit")
    tap(720, 650)
    wait("Daily dare")
    tap(1140, 721)
    wait("Erase & restart")
    tap(920, 578)
    wait("Circle a stop")
    assert save()["Seed"] == 20260105

    plays = []
    for stage in range(6):
        wait("Circle a stop")
        assert save()["Stage"] == stage
        page.keyboard.press("1")
        wait("Reply with")
        for _ in range(40):
            run = save()
            if not run or run["State"] != 1:
                break
            wait("Turn " + str(run["Turn"]))
            wait("Reply with")
            labels = page.evaluate("labels")
            hits, hurts = [[int(t.split()[1]) for t in labels if re.fullmatch(prefix + r" \d+", t)]
                           for prefix in ("Deal", "Take")]
            assert len(hits) == len(hurts) == 4, labels
            if run["Redraws"] and not any("ONE-UP!" in t for t in labels) and max(hits) < run["Enemy"]:
                page.keyboard.press("r")
                wait("Redraw " + str(run["Redraws"] - 1))
                continue
            # Prefer a knockout, otherwise trade each lost HP for at least two damage.
            scores = [1000 if d >= run["Enemy"] else d - 2 * h for d, h in zip(hits, hurts)]
            slot = scores.index(max(scores))
            plays.append(slot + 1)
            before = page.evaluate(SAVE)
            page.keyboard.press(str(slot + 1))
            page.wait_for_function(f"old => {SAVE} !== old", arg=before)
            after = save()
            if after and after["State"] == 1:
                assert after["Enemy"] == run["Enemy"] - hits[slot]
                assert after["Hp"] == run["Hp"] - hurts[slot]
        if stage == 5:
            break
        wait("Skip & heal")
        if stage == 0:
            shot("draft")
        if save()["Hp"] < 34:
            tap(720, 690)
        else:
            page.keyboard.press("3")
        if stage in (1, 3):
            wait("Upgrade a card")
            if stage == 1:
                shot("snack")
                page.keyboard.press("1")
            else:
                tap(720, 674)
                wait("Pick one drawing")
                tap(243, 310)
                wait("Circle a stop")
                assert save()["Deck"][0] >= 18

    wait("6 / 6 tables cleared")
    shot("ending")
    assert not save() and set(plays) == {1, 2, 3, 4}
    tap(1058, 683)
    wait("Daily dare")
    assert page.evaluate("localStorage.getItem('TummyRumble.wins')") == "1"
    print(f"Save, settings, previews, all four slots, rewards and 6 wins passed in {len(plays)} turns.")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("url")
    parser.add_argument("--screenshots", type=Path)
    args = parser.parse_args()
    errors = []
    with sync_playwright() as browser_api:
        browser = browser_api.chromium.launch(executable_path=shutil.which("chromium"))
        page = browser.new_page(viewport={"width": 1440, "height": 810})
        page.on("pageerror", lambda error: errors.append(str(error)))
        page.on("response", lambda res: errors.append(res.url) if res.status >= 400 else None)
        try:
            play(page, args.url, args.screenshots)
        except Exception:
            print("Last visible labels:", page.evaluate("window.labels"), "Errors:", errors)
            raise
        finally:
            browser.close()
    assert not errors, errors


if __name__ == "__main__":
    main()
