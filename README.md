# Unity 2D Slot Machine

## Game Overview
A 3-reel, 4-symbol slot machine built in Unity 6 (6000.3.9f1) with C#. Set a bet, spin the reels and match all three symbols to win.

### How to Play
1. Use the right and left arrows to raise or lower the bet (steps of 10).
2. Press **YES** to spin. The bet is deducted from your balance.
3. Press **NO** to reset the bet.
4. The reels stop one by one. Three matching symbols pay out.
5. When the balance reaches 0, the **Add Balance** pop-up appears.

The starting balance is 1000.

### Payouts

| Combination | Payout |
|---|---|
| 7 - 7 - 7 | 25 × bet |
| BAR - BAR - BAR | 18 × bet |
| Bell - Bell - Bell | 12 × bet |
| Cherry - Cherry - Cherry | 8 × bet |

Each reel picks one of 4 symbols independently with equal probability. Any three of a kind occurs with a probability of 1/16 (6.25%), and the theoretical return to player is about 98.4%.

## Running the WebGL Build
The build is in `/Build`. It must be served over HTTP, so opening `index.html` directly may not work.

1. Clone the repository.
2. Open a terminal in `/Build`.
3. Run `python -m http.server 8000`.
4. Open `http://localhost:8000` in a browser.

## Additional Features
- Add Balance pop-up to continue playing after running out of money.
- Reels stop one after another to build suspense.
- Different payout for each symbol.

## My Approach
I separated the game logic from the animation so each script has one job.

| Script | Responsibility |
|---|---|
| `SlotMachine` | Picks random results, starts the reels and checks for a win |
| `ReelSpin` | Animates one reel and stops it on the given symbol |
| `BetManager` | Handles bet, balance, payouts and main UI |
| `BalancePopup` | Handles the Add Balance pop-up |

- **RNG:** `UnityEngine.Random.Range` chooses each result before the spin starts. The animation only displays it.
- **Animation:** A coroutine with cubic ease-out starts fast and slows to an exact stop. Symbols wrap from bottom to top, hidden by a Sprite Mask, so 4 sprites form an endless strip.
- **Input safety:** Bet and spin buttons are ignored while the reels are moving.

## Possible Improvements
- Sound effects and win animations
- Saving the balance between sessions
