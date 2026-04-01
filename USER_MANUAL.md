# ✈️ FLY THE PLANE - USER MANUAL

## 📋 TABLE OF CONTENTS
1. [Game Overview](#game-overview)
2. [Setup Instructions](#setup-instructions)
3. [Ground Mode Controls](#ground-mode-controls)
4. [Flight Mode Controls](#flight-mode-controls)
5. [Advanced Features](#advanced-features)
6. [Tips & Tricks](#tips--tricks)
7. [Troubleshooting](#troubleshooting)

---

## 🎮 GAME OVERVIEW

**Fly The Plane** is a realistic flight simulator where you control an aircraft from ground takeoff to flight and landing. The game features two distinct modes:

- **Ground Mode**: Taxi the plane on the runway
- **Flight Mode**: Fly the plane with full 3D controls

---

## 🛠️ SETUP INSTRUCTIONS

### Required Components on Plane GameObject:
1. **Rigidbody** - For physics simulation
2. **GroundMovement.cs** - Ground controls
3. **FlightMovement.cs** - Flight controls
4. **PlaneFlightManager.cs** - Mode switching
5. **PropellerRotation.cs** - (Optional) Propeller animation
6. **TyreRotation.cs** - (Optional) Wheel rotation
7. **LandingGear.cs** - (Optional) Retractable landing gear
8. **Tyre.cs** - (Optional) Steering wheel animation

### Script Configuration:
- Assign all necessary transforms (propellers, wheels, landing gear)
- Configure Rigidbody: Mass = 100, Use Gravity = true
- Adjust speed/rotation values in Inspector as needed

---

## 🛬 GROUND MODE CONTROLS

**Default Mode** - Plane starts in Ground Mode

### Basic Controls:
| Key | Action | Description |
|-----|--------|-------------|
| **W** | Accelerate | Move forward, build up speed |
| **S** | Reverse | Move backward or slow down |
| **A** | Turn Left | Steer left (only while moving) |
| **D** | Turn Right | Steer right (only while moving) |
| **Space** | Brake | Quick stop with strong braking |
| **M** | Take Off | Switch to Flight Mode |

### Ground Mode Features:
- ✅ **Realistic acceleration/deceleration**
- ✅ **Speed-based turning** (harder to turn at high speeds)
- ✅ **No turning at zero speed** (like a real vehicle)
- ✅ **Emergency braking** with Space bar
- ✅ **Animated wheels** rotate based on speed
- ✅ **Steering wheels** turn with A/D input

### Ground Mode Tips:
- Build up speed before taking off (around 20-30 m/s recommended)
- Use Space to brake quickly if going too fast
- The faster you go, the wider your turns will be

---

## ✈️ FLIGHT MODE CONTROLS

**Activated by pressing M** in Ground Mode

### Basic Flight Controls:
| Key | Action | Axis | Description |
|-----|--------|------|-------------|
| **W** | Speed Up | Thrust | Increase forward speed |
| **S** | Slow Down | Thrust | Decrease forward speed |
| **A** | Yaw Left | Y-Axis | Turn nose left |
| **D** | Yaw Right | Y-Axis | Turn nose right |
| **Q** | Roll Left | Z-Axis | Tilt/bank left |
| **E** | Roll Right | Z-Axis | Tilt/bank right |
| **U** | Pitch Up | X-Axis | Nose up (climb) |
| **P** | Pitch Down | X-Axis | Nose down (descend) |
| **Y** | Toggle Landing Gear | - | Retract/deploy landing gear |
| **M** | Land | - | Switch back to Ground Mode |

### Flight Physics:
- ✅ **Automatic lift generation** when speed > 10 m/s
- ✅ **Gravity simulation** (plane will fall if too slow)
- ✅ **Speed carries over** from Ground Mode
- ✅ **Realistic drag and momentum**
- ✅ **Propeller speed increases** with plane speed

### Flight Mode Tips:
- Maintain speed above 10-15 m/s to stay airborne
- Use **Q/E** to bank into turns for smoother flight
- Combine **A/D (Yaw)** + **Q/E (Roll)** for coordinated turns
- Use **U** to climb and gain altitude
- Use **P** carefully to descend (too steep = crash)

---

## 🔧 ADVANCED FEATURES

### Landing Gear System
- **Y Key** (Flight Mode only) - Toggle landing gear
- Gear automatically **rotates and translates** smoothly
- Deploy gear before landing for safe touchdown
- Retract gear in flight to reduce drag

### Propeller Animation
- Propellers rotate based on plane speed
- **Idle RPM**: 500 (engine running, plane stationary)
- **Max RPM**: 2,500 (at full speed)
- Smooth acceleration/deceleration

### Wheel Systems
- **Tyre Rotation**: Wheels spin based on movement speed
- **Tyre Steering**: Front wheels turn with A/D input
- Realistic physics-based rotation calculations

---

## 💡 TIPS & TRICKS

### Taking Off:
1. Start in Ground Mode
2. Hold **W** to accelerate down the runway
3. Build speed to 25-30 m/s
4. Press **M** to switch to Flight Mode
5. Gently press **U** to pitch up and climb
6. Retract landing gear with **Y** once airborne

### Flying:
1. Maintain speed with **W/S**
2. Use **A/D** for gentle turns
3. Use **Q/E + A/D** for sharp banked turns
4. Use **U/P** to control altitude
5. Keep speed above 15 m/s to maintain lift

### Landing:
1. Approach runway at moderate speed (20-30 m/s)
2. Press **Y** to deploy landing gear
3. Use **P** to descend gradually
4. Align with runway using **A/D**
5. Reduce speed with **S** as you descend
6. Press **M** to switch to Ground Mode when close to ground
7. Use **Space** to brake after touchdown

---

## ⚠️ TROUBLESHOOTING

### Problem: Plane won't move
**Solutions:**
- Check Rigidbody mass (should be 100)
- Increase acceleration/speed values in Inspector
- Make sure scripts are enabled

### Problem: Plane falls when taking off
**Solutions:**
- Build more speed before pressing M (25+ m/s recommended)
- Increase liftForce in FlightMovement.cs
- Pitch up (press U) immediately after takeoff

### Problem: Can't turn on ground
**Solutions:**
- Make sure plane is moving (speed > 0.5 m/s)
- Turning is disabled at zero speed (realistic behavior)
- Increase speed first, then turn

### Problem: Plane is too sensitive/sluggish
**Solutions:**
- **Too sensitive**: Reduce rotation speed values in Inspector
- **Too sluggish**: Increase rotation speed values
- Adjust acceleration/deceleration rates

### Problem: Landing gear won't fold
**Solutions:**
- Make sure you're in Flight Mode
- Check that landing gear parts are assigned in Inspector
- Verify FlightMovement reference is set

### Problem: Propeller not spinning
**Solutions:**
- Check propeller blade transforms are assigned
- Verify rotation axis is correct (usually Z-axis forward)
- Make sure PropellerRotation script is enabled

---

## 📊 DEFAULT SETTINGS REFERENCE

### Ground Movement:
- Max Speed: 25 m/s
- Acceleration: 10 m/s²
- Deceleration: 8 m/s²
- Brake Force: 20 m/s²
- Base Turn Speed: 120°/s

### Flight Movement:
- Max Speed: 100 m/s
- Acceleration: 15 m/s²
- Pitch Speed: 50°/s
- Yaw Speed: 40°/s
- Roll Speed: 80°/s
- Lift Force: 300 N
- Min Speed for Lift: 10 m/s

### Propeller:
- Idle RPM: 500
- Max RPM: 2,500
- Acceleration Rate: 1,000 RPM/s

### Landing Gear:
- Fold Speed: 2
- Folded Rotation: (90°, 0°, 0°)
- Folded Position Offset: (0, 0.5, 0)

---

## 🎯 CONTROLS QUICK REFERENCE

### GROUND MODE
```
W/S      - Forward/Backward
A/D      - Turn Left/Right
Space    - Brake
M        - Take Off (switch to Flight)
```

### FLIGHT MODE
```
W/S      - Speed Up/Down
A/D      - Yaw Left/Right
Q/E      - Roll Left/Right
U/P      - Pitch Up/Down
Y        - Toggle Landing Gear
M        - Land (switch to Ground)
```

---

## 🏆 MASTERING THE GAME

1. **Practice ground taxiing** before attempting flight
2. **Learn to control speed** - it's crucial for both modes
3. **Master coordinated turns** using Roll + Yaw together
4. **Practice landings** - hardest part of flying!
5. **Experiment with settings** to find your preferred controls

---

## 📞 SUPPORT

For issues or questions:
- Check that all scripts are properly attached
- Verify all transforms are assigned in Inspector
- Review console for error messages
- Adjust physics settings if behavior is unexpected

---

**Version 1.0** | Created: November 2025

Enjoy flying! ✈️🌤️
