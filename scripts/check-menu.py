import shutil
import sys

from playwright.sync_api import expect, sync_playwright


url = sys.argv[1].rstrip("/") + "/"
chrome = shutil.which("google-chrome")
if chrome is None:
    sys.exit("google-chrome is required for the arcade navigation check")

with sync_playwright() as playwright:
    browser = playwright.chromium.launch(executable_path=chrome, chromium_sandbox=True)
    page = browser.new_page()
    errors = []
    page.on("pageerror", lambda error: errors.append(str(error)))
    page.goto(url)
    menu = page.get_by_role("navigation", name="Choose a game")
    board = page.locator("#playfield")
    expect(menu).to_be_visible(timeout=30_000)
    expect(board).to_have_count(0)

    for title in ("Galaga", "Space Invaders", "Arkanoid", "Pac-Man", "Donkey Kong"):
        row = menu.get_by_role("listitem").filter(has_text=title)
        expect(row).to_be_visible()
        if not row.get_by_role("link").count():
            expect(row).to_contain_text("Not included in this build")

    menu.get_by_role("link", name="Play Galaga").click()
    expect(board.locator("rect").first).to_be_visible()
    page.get_by_role("link", name="Back to game menu").click()
    expect(menu).to_be_visible()
    expect(board).to_have_count(0)
    page.go_back()
    expect(board).to_be_focused()
    page.keyboard.press("Escape")
    expect(menu).to_be_visible()

    page.goto(url + "?game=not-a-game")
    expect(menu.get_by_role("status")).to_contain_text("isn't available")
    expect(board).to_have_count(0)
    if errors:
        sys.exit("\n".join(errors))
    browser.close()
print("Verified the arcade menu, launch, return and unavailable-game handling.")
