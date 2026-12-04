# Selected User Stories Specification

**Generated Date:** 2026-12-04  
**Project / Space:** BHS (Bullet Hell Space Shooter)  
**Total Stories:** 13  
**Total Story Points:** 53 SP  

---

## Executive Summary Table

| Key | Summary | Parent Epic | Story Points | Priority | Status |
| :--- | :--- | :--- | :---: | :---: | :---: |
| [BHS-36](https://cs365fa26-digipen.atlassian.net/browse/BHS-36) | US-013: Echo Recording Input | Temporal Echo System (BHS-5) | 8 | Medium | Done |
| [BHS-37](https://cs365fa26-digipen.atlassian.net/browse/BHS-37) | US-014: Recording Duration Limit | Temporal Echo System (BHS-5) | 3 | Medium | Done |
| [BHS-39](https://cs365fa26-digipen.atlassian.net/browse/BHS-39) | US-015: Recording Visual Indicator | Temporal Echo System (BHS-5) | 3 | Medium | Done |
| [BHS-41](https://cs365fa26-digipen.atlassian.net/browse/BHS-41) | US-016: Echo Storage | Temporal Echo System (BHS-5) | 3 | Medium | Done |
| [BHS-43](https://cs365fa26-digipen.atlassian.net/browse/BHS-43) | US-017: Recording Overwrite | Temporal Echo System (BHS-5) | 2 | Medium | Done |
| [BHS-45](https://cs365fa26-digipen.atlassian.net/browse/BHS-45) | US-018: Echo Deployment | Temporal Echo System (BHS-5) | 5 | Medium | To Do |
| [BHS-47](https://cs365fa26-digipen.atlassian.net/browse/BHS-47) | US-019: Echo Visual Appearance | Temporal Echo System (BHS-5) | 3 | Medium | To Do |
| [BHS-49](https://cs365fa26-digipen.atlassian.net/browse/BHS-49) | US-020: Echo Path Accuracy | Temporal Echo System (BHS-5) | 8 | Medium | To Do |
| [BHS-89](https://cs365fa26-digipen.atlassian.net/browse/BHS-89) | US-021: Echo Firing Sync | Temporal Echo System (BHS-5) | 5 | Medium | To Do |
| [BHS-90](https://cs365fa26-digipen.atlassian.net/browse/BHS-90) | US-022: Echo Cooldown | Progression Systems (BHS-7) | 3 | Medium | Done |
| [BHS-91](https://cs365fa26-digipen.atlassian.net/browse/BHS-91) | US-023: Echo Drop Collection | Temporal Echo System (BHS-5) | 5 | Medium | Done |
| [BHS-92](https://cs365fa26-digipen.atlassian.net/browse/BHS-92) | US-024: Echo Decoy Functionality | Temporal Echo System (BHS-5) | 5 | Medium | Done |
| [BHS-93](https://cs365fa26-digipen.atlassian.net/browse/BHS-93) | US-025: Cooldown Timer Display | Temporal Echo System (BHS-5) | 3 | Medium | To Do |

---

## Detailed User Stories

### [BHS-36](https://cs365fa26-digipen.atlassian.net/browse/BHS-36) — US-013: Echo Recording Input
- **Parent:** Temporal Echo System (`BHS-5`)
- **Story Points:** 8
- **Priority:** Medium
- **Status:** Done

#### Narrative
> **As a** player,  
> **I want to** record my movement by holding Shift,  
> **so that I can** create strategic path recordings for later deployment.

#### Acceptance Criteria
- [ ] Shift key (hold) initiates recording
- [ ] Right mouse button (hold) as alternative recording input
- [ ] Recording captures: position, movement direction, firing actions
- [ ] Recording stops when key/mouse button is released
- [ ] Recording stops automatically at max duration

---

### [BHS-37](https://cs365fa26-digipen.atlassian.net/browse/BHS-37) — US-014: Recording Duration Limit
- **Parent:** Temporal Echo System (`BHS-5`)
- **Story Points:** 3
- **Priority:** Medium
- **Status:** Done

#### Narrative
> **As a** player,  
> **I want to** have recordings limited to 3 seconds maximum duration,  
> **so that I can** plan strategic, focused echo deployments.

#### Acceptance Criteria
- [ ] Maximum recording duration: exactly 3.0 seconds
- [ ] Recording stops automatically at 3.0 seconds
- [ ] Visual countdown timer shows remaining recording time
- [ ] Recording cannot exceed 3.0 seconds under any circumstances

---

### [BHS-39](https://cs365fa26-digipen.atlassian.net/browse/BHS-39) — US-015: Recording Visual Indicator
- **Parent:** Temporal Echo System (`BHS-5`)
- **Story Points:** 3
- **Priority:** Medium
- **Status:** Done

#### Narrative
> **As a** player,  
> **I want to** see a visual indicator during recording,  
> **so that I can** know when I'm actively capturing movement.

#### Acceptance Criteria
- [ ] Clear visual effect appears during active recording
- [ ] Effect: time-distortion shimmer on player ship
- [ ] Indicator is highly visible against game background
- [ ] Indicator disappears immediately when recording stops

---

### [BHS-41](https://cs365fa26-digipen.atlassian.net/browse/BHS-41) — US-016: Echo Storage
- **Parent:** Temporal Echo System (`BHS-5`)
- **Story Points:** 3
- **Priority:** Medium
- **Status:** Done

#### Narrative
> **As a** player,  
> **I want to** store one echo recording until deployment,  
> **so that I can** use my recorded path when strategically optimal.

#### Acceptance Criteria
- [ ] Exactly one echo recording can be stored at any time
- [ ] Stored echo persists until deployed or overwritten
- [ ] Stored echo persists between waves (not between runs)
- [ ] Visual indicator shows echo is stored and ready

---

### [BHS-43](https://cs365fa26-digipen.atlassian.net/browse/BHS-43) — US-017: Recording Overwrite
- **Parent:** Temporal Echo System (`BHS-5`)
- **Story Points:** 2
- **Priority:** Medium
- **Status:** Done

#### Narrative
> **As a** player,  
> **I want to** overwrite my previous recording with a new one,  
> **so that I can** adapt my strategy to changing battle conditions.

#### Acceptance Criteria
- [ ] Starting new recording overwrites previous recording
- [ ] No confirmation prompt required
- [ ] Previous echo is lost without warning or recovery option

---

### [BHS-45](https://cs365fa26-digipen.atlassian.net/browse/BHS-45) — US-018: Echo Deployment
- **Parent:** Temporal Echo System (`BHS-5`)
- **Story Points:** 5
- **Priority:** Medium
- **Status:** To Do

#### Narrative
> **As a** player,  
> **I want to** deploy my echo by pressing E,  
> **so that I can** activate my recorded path at will.

#### Acceptance Criteria
- [ ] E key deploys stored echo
- [ ] Right mouse click as alternative deployment input
- [ ] Deployment fails silently if no echo is recorded
- [ ] Deployment fails silently if on cooldown
- [ ] Echo spawns at player's exact position when deployed

---

### [BHS-47](https://cs365fa26-digipen.atlassian.net/browse/BHS-47) — US-019: Echo Visual Appearance
- **Parent:** Temporal Echo System (`BHS-5`)
- **Story Points:** 3
- **Priority:** Medium
- **Status:** To Do

#### Narrative
> **As a** player,  
> **I want to** see my echo as a semi-transparent cyan ghost ship,  
> **so that I can** clearly distinguish it from my main ship.

#### Acceptance Criteria
- [ ] Echo appears as semi-transparent cyan ghost ship
- [ ] Opacity: exactly 60%
- [ ] Echo has trailing light effect
- [ ] Echo color: matches player ship cyan
- [ ] Echo is visually distinct from player ship at all times

---

### [BHS-49](https://cs365fa26-digipen.atlassian.net/browse/BHS-49) — US-020: Echo Path Accuracy
- **Parent:** Temporal Echo System (`BHS-5`)
- **Story Points:** 8
- **Priority:** Medium
- **Status:** To Do

#### Narrative
> **As a** player,  
> **I want to** have my echo replicate my recorded path with 100% accuracy,  
> **so that I can** rely on predictable echo behavior for strategy.

#### Acceptance Criteria
- [ ] Echo replicates exact recorded path
- [ ] Echo timing matches original recording perfectly
- [ ] Echo speed matches original recording
- [ ] Echo direction matches original recording
- [ ] 100% path replication accuracy under all conditions

---

### [BHS-89](https://cs365fa26-digipen.atlassian.net/browse/BHS-89) — US-021: Echo Firing Sync
- **Parent:** Temporal Echo System (`BHS-5`)
- **Story Points:** 5
- **Priority:** Medium
- **Status:** To Do

#### Narrative
> **As a** player,  
> **I want to** have my echo fire projectiles in sync with my current actions,  
> **so that I can** double my damage output during combat.

#### Acceptance Criteria
- [ ] Echo fires projectiles at same time as player during deployment
- [ ] Echo projectiles have identical properties to player's current projectiles
- [ ] Echo projectile damage: 1.0x (base, matches player damage)
- [ ] Firing synchronization is frame-perfect
- [ ] Echo fires only if player fires during deployment

---

### [BHS-90](https://cs365fa26-digipen.atlassian.net/browse/BHS-90) — US-022: Echo Cooldown
- **Parent:** Progression Systems (`BHS-7`)
- **Story Points:** 3
- **Priority:** Medium
- **Status:** Done

#### Narrative
> **As a** player,  
> **I want to** have a 15-second cooldown on echo deployment,  
> **so that I can** manage my echo usage strategically.

#### Acceptance Criteria
- [ ] Cooldown duration: exactly 15.0 seconds (base)
- [ ] Cooldown starts immediately after successful deployment
- [ ] Cooldown prevents any new deployments
- [ ] Cooldown timer continues during pause menu
- [ ] Cooldown timer resets on new run start

---

### [BHS-91](https://cs365fa26-digipen.atlassian.net/browse/BHS-91) — US-023: Echo Drop Collection
- **Parent:** Temporal Echo System (`BHS-5`)
- **Story Points:** 5
- **Priority:** Medium
- **Status:** Done

#### Narrative
> **As a** player,  
> **I want to** have my echo automatically collect drops within 32 units,  
> **so that I can** safely gather rewards from dangerous areas.

#### Acceptance Criteria
- [ ] Echo automatically collects drops it touches
- [ ] Collection range: exactly 32 units radius
- [ ] Collected drops are added to player's inventory
- [ ] Visual feedback confirms collection (drop disappears, score increases)
- [ ] Echo can collect multiple drops simultaneously within range

---

### [BHS-92](https://cs365fa26-digipen.atlassian.net/browse/BHS-92) — US-024: Echo Decoy Functionality
- **Parent:** Temporal Echo System (`BHS-5`)
- **Story Points:** 5
- **Priority:** Medium
- **Status:** Done

#### Narrative
> **As a** player,  
> **I want to** use my echo as a decoy to draw enemy bullet fire,  
> **so that I can** employ defensive tactical positioning.

#### Acceptance Criteria
- [ ] Enemy bullets target echo as valid collision target
- [ ] Echo can be hit by enemy bullets
- [ ] Hits on echo do NOT affect player health
- [ ] Echo is destroyed by one enemy bullet hit (unless Echo Shield upgraded)
- [ ] Echo continues to move after being hit (if not destroyed)

---

### [BHS-93](https://cs365fa26-digipen.atlassian.net/browse/BHS-93) — US-025: Cooldown Timer Display
- **Parent:** Temporal Echo System (`BHS-5`)
- **Story Points:** 3
- **Priority:** Medium
- **Status:** To Do

#### Narrative
> **As a** player,  
> **I want to** see a cooldown timer display in the HUD,  
> **so that I can** plan my next echo deployment.

#### Acceptance Criteria
- [ ] Timer displayed in HUD
- [ ] Timer counts down from deployment moment
- [ ] Timer shows "Echo: READY" when available
- [ ] Timer shows "Echo: X.Xs" when on cooldown
- [ ] Timer updates in real-time (at least 10 times per second)
