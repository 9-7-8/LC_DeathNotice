# Testing

Game test: Debug build + Modpack Builder's two-copy LAN smoke test (`lan.py run MP-<x> <out> --deathnotice-test [--dn-need-translator] [--dn-buy-translator]`), with Blame Finder and the Core essentials (Coroner is one). The client dies on Experimentation, the host stays alive. Lines in the log start `DN FACT` / `DN PASS` / `DN FAIL`.

| Date | Version | Run | Result |
|---|---|---|---|
| 2026-12-08 | 0.1.0 dev | LAN 1 | Host and client both got the pop-up with Coroner's cause, but each picked a different Coroner line, and the dead client's pop-up was hidden behind the death screen |
| 2026-12-08 | 0.1.0 dev | LAN 2 | Same line on both screens (seeded). The dead client's tip was still invisible while spectating |
| 2026-12-08 | 0.1.0 dev | LAN 3 | Build error; the run used the LAN 2 build (no new information) |
| 2026-12-08 | 0.1.0 dev | LAN 4 | Diagnosis: while dead, IngamePlayerHUD's alpha is 0, so tips and banners are invisible to spectators |
| 2026-12-08 | 0.1.0 dev | LAN 5 | Spectator copy of the tip panel shows, but faint (the spectator screen was still fading in) |
| 2026-12-08 | 0.1.0 | LAN 6 | All pass; pictures: clear on both screens (docs/alive.png, docs/spectating.png) |
| 2026-12-08 | 0.1.0 | LAN 7, NeedsSignalTranslator on, no translator | No pop-up on either side; "Signal translator" found in the unlockables list |
| 2026-12-08 | 0.1.0 | LAN 8, NeedsSignalTranslator on, host buys it | Both sides showed the pop-up |
| 2026-12-09 | 0.1.1 | LAN 9, lock off (5gy slim: test bookkeeping Debug-only) | All pass on both sides (popup1_on_screen, popup1_coroner_cause, translator_entry_found); 0 differences; Blame Finder: LethalLevelLoader 1 known error + 2 vanilla, none from us |

Every run: 0 "Only the server can reparent" errors, 0 differences between host and client, nothing in Blame Finder's report from Death Notice.
Not tested: two people playing; several deaths close together (the queue); the Banner style on screen.
