# Security Policy — [GAME_TITLE]

## Scope

This policy covers:
- The game client (Unity build)
- The Modulifyr Speedline storefront (speedline.modulifyr.com)
- The purchase and download infrastructure (Paddle webhooks, Firebase Firestore)

---

## Reporting a Vulnerability

Do not open a public GitHub issue for a security vulnerability.

Report security issues directly to:

**Email:** security@modulifyr.com  
**Subject line:** `[SECURITY] [GAME_TITLE] — brief description`

Include:
- What the vulnerability is
- How to reproduce it
- What impact you believe it has
- Any suggested fix if you have one

We will acknowledge receipt within 48 hours and aim to resolve confirmed issues within 14 days depending on severity.

---

## What Counts as a Security Issue

Report any of the following:

- Purchase bypass — accessing paid game content without a valid completed transaction
- Download URL exposure — accessing download links without an authenticated, owning account
- Account takeover — ability to access or modify another user's account or library
- Firebase Firestore rules bypass — reading or writing another user's data
- Paddle webhook spoofing — triggering library grants without a valid Paddle transaction
- Credential exposure — API keys, secrets, or tokens found in this repository or build artifacts
- Any vulnerability that could affect player data or payment records

---

## Out of Scope

- Issues in third-party services (Firebase, Paddle, Vercel, Steam). Report those directly to the respective vendor.
- Game balance exploits, cheats, or save file manipulation in single-player titles.
- Issues that require physical access to a device.

---

## Our Commitments

- We will not take legal action against researchers who follow this policy and report in good faith.
- We will keep reports confidential.
- We will credit researchers who report valid issues if they wish to be credited.

---

*Modulifyr Speedline — A Division of Modulifyr · security@modulifyr.com*