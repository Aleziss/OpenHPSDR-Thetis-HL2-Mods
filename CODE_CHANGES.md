# Code changes — VA2CST mods on Thetis v2.10.3.15

This page shows **only the parts that were changed** in [MI0BOT's Thetis v2.10.3.15](https://github.com/mi0bot/OpenHPSDR-Thetis/releases/tag/v2.10.3.15), file by file, with a few unchanged lines around each change to show where it goes. Lines starting with `+` were added, lines starting with `-` were removed.

The complete modified files are in the [`Project Files/Source`](Project%20Files/Source) folder of this repository. Every addition is marked `// VA2CST:`. Back to the [README](README.md).

| File | Project | Section |
|---|---|---|
| `Project Files/Source/Console/console.cs` | Thetis (`Thetis.exe`) | [console.cs](#consolecs) |
| `Project Files/Source/Console/CAT/CATCommands.cs` | Thetis (`Thetis.exe`) | [CATCommands.cs](#catcommandscs) |
| `Project Files/Source/Console/CAT/CATParser.cs` | Thetis (`Thetis.exe`) | [CATParser.cs](#catparsercs) |
| `Project Files/Source/Console/CAT/CATStructs.xml` | Thetis (copied next to `Thetis.exe`) | [CATStructs.xml](#catstructsxml) |
| `Project Files/Source/Console/Midi2CatCommands.cs` | Thetis (`Thetis.exe`) | [Midi2CatCommands.cs](#midi2catcommandscs) |
| `Project Files/Source/Midi2Cat/Midi2Cat.Data/CatCmdDb.cs` | Midi2Cat (`Midi2Cat.dll`) | [CatCmdDb.cs](#catcmddbcs) |

---

## console.cs

`Project Files/Source/Console/console.cs`

### 1. `enum AutoTuneState` — new state for the reset/bypass command

Added at the **end** of the enum, so no existing value changes.

```diff
             WaitRF,
             Tuning,
             Fault,
+            Bypass,                                                 // VA2CST: Tuner reset/bypass requested (SHIFT+TUN)
         }
 
         public enum ProtocolEvent
```

### 2. Declarations before `AutoTuningHL2()` — new variables, longer time limit, entry points for CAT and MIDI

- `key_was_high`: last state of the KEY line (In2), to detect the TUNE button.
- `hl2_remote_request`: request received from CAT or MIDI, used once by `ProtocolEvent.Start`.
- `TUNE_TIMEOUT`: 125 (~20 s) → 225 (~35 s). `AutoTuningHL2()` is called about every 160 ms; the constant is a `byte` (maximum 255, ~40 s).
- `HL2TunerRequest()`: same path as a click on TUN with CTRL (auto tune) or SHIFT (reset/bypass). Runs on the UI thread (`BeginInvoke`) and does nothing unless the IO Board auto tune is ready, so a CAT or MIDI command can never start a normal TUN carrier.
- `HL2TunerStop()` and `HL2AutoTuneActive`: used by `ZZTT0;` and `ZZTT;`.

```diff
         private AutoTuneState auto_tuning = AutoTuneState.Disabled; // MI0BOT: Holds state when the Auto TUN button is active
         private int tune_timeout = 0;                               // MI0BOT: Auto tune timeout
         private int fault_timeout = 0;                              
-        const byte TUNE_TIMEOUT = 125;
+        private bool key_was_high = false;                          // VA2CST: Tracks In2 state for HIGH-to-LOW transition detection
+        private AutoTuneState hl2_remote_request = AutoTuneState.Idle; // VA2CST: Pending CAT/MIDI request (StartTune = auto tune, Bypass = tuner reset/bypass)
+        const byte TUNE_TIMEOUT = 225;                              // VA2CST: ~35 s, longer than IO Board firmware 0xFD timeout (30 s) (was 125 = ~20 s)
         const byte FAULT_TIMEOUT = 50;
 
+        // VA2CST: Auto tune (same as CTRL+TUN) or tuner reset/bypass (same as SHIFT+TUN) requested by CAT (ZZTT / ZZTY) or MIDI
+        public void HL2TunerRequest(bool bypass)
+        {
+            if (this.InvokeRequired)
+            {
+                this.BeginInvoke(new Action(() => HL2TunerRequest(bypass)));
+                return;
+            }
+
+            // Only when the IO Board auto tune is ready, otherwise TUN would start a normal carrier
+            if (HardwareSpecific.Model != HPSDRModel.HERMESLITE ||
+                SetupForm.HL2IOBoardPresent == false ||
+                !PowerOn ||
+                chkTUN.Checked ||
+                (AutoTuneState.Idle != auto_tuning && AutoTuneState.Fault != auto_tuning))
+                return;
+
+            hl2_remote_request = bypass ? AutoTuneState.Bypass : AutoTuneState.StartTune;
+            chkTUN.Checked = true;                                  // Same path as a click on TUN
+        }
+
+        // VA2CST: Stops an auto tune in progress (same as releasing TUN)
+        public void HL2TunerStop()
+        {
+            if (this.InvokeRequired)
+            {
+                this.BeginInvoke(new Action(() => HL2TunerStop()));
+                return;
+            }
+
+            if (HL2AutoTuneActive)
+                chkTUN.Checked = false;
+        }
+
+        // VA2CST: True while an IO Board auto tune is in progress
+        public bool HL2AutoTuneActive
+        {
+            get
+            {
+                return AutoTuneState.StartTune == auto_tuning ||
+                       AutoTuneState.WaitRF == auto_tuning ||
+                       AutoTuneState.Tuning == auto_tuning;
+            }
+        }
+
         bool AutoTuningHL2(ProtocolEvent protocolEvent)
         {
             bool returnCode = false;
```

### 3. `AutoTuningHL2()` → `case ProtocolEvent.Start` — CAT/MIDI request for auto tune

The CTRL test now also accepts an auto tune request from CAT or MIDI.

```diff
             { 
 
                 case ProtocolEvent.Start:                            // The tune key has been pressed
-                    if (Control.ModifierKeys == Keys.Control &&
+                    AutoTuneState remoteRequest = hl2_remote_request;   // VA2CST: CAT/MIDI request, used only once
+                    hl2_remote_request = AutoTuneState.Idle;
+                    if ((Control.ModifierKeys == Keys.Control || AutoTuneState.StartTune == remoteRequest) &&    // VA2CST: or CAT/MIDI auto tune
                     SetupForm.HL2IOBoardPresent == true &&
                     (AutoTuneState.Idle == auto_tuning ||
                     AutoTuneState.Fault == auto_tuning))
```

### 4. `AutoTuningHL2()` → `case ProtocolEvent.Start` — SHIFT+TUN

SHIFT+TUN (or a CAT/MIDI reset/bypass request) selects the `Bypass` state. `returnCode = true` hands control to the auto tune routine, so Thetis does **not** transmit.

```diff
                         auto_tuning = AutoTuneState.StartTune;
                         returnCode = true;
                     }
+                    else if ((Control.ModifierKeys == Keys.Shift || AutoTuneState.Bypass == remoteRequest) &&  // VA2CST: SHIFT+TUN or CAT/MIDI = tuner reset/bypass
+                    SetupForm.HL2IOBoardPresent == true &&
+                    (AutoTuneState.Idle == auto_tuning ||
+                    AutoTuneState.Fault == auto_tuning))
+                    {
+                        auto_tuning = AutoTuneState.Bypass;                 // VA2CST: No RF, reset/bypass command sent on next I2C cycle
+                        returnCode = true;
+                    }
                     break;
 
                 case ProtocolEvent.Idle:                            // Protocol is idle
```

### 5. `AutoTuningHL2()` → `case ProtocolEvent.Idle` — send the reset/bypass command

On the next I2C cycle, Thetis writes **2** to `REG_ANTENNA_TUNER` and releases TUN. The IO Board firmware (v1.6 or later) makes the 70 ms START pulse and sets the register back to 0.

```diff
                             chkTUN.Text = "AUTO";
                             break;
 
+                        case AutoTuneState.Bypass:                  // VA2CST: Send reset/bypass command (2), IO Board makes the 70 ms START pulse (AH-4: pass-thru, LDG: toggles bypass)
+                            ioBoard.writeRequest(IOBoard.Registers.REG_ANTENNA_TUNER, 2);
+                            auto_tuning = AutoTuneState.Idle;
+                            infoBar.Warning("");                            // VA2CST: Clear a previous fault message
+                            chkTUN.Text = "TUN";
+                            chkTUN.Checked = false;                         // VA2CST: Release TUN, no RF was sent
+                            break;
+
                         case AutoTuneState.Fault:                  // Auto tune has had a fault time out the message
                             if (fault_timeout++ >= FAULT_TIMEOUT)
                             {
```

### 6. `AutoTuningHL2()` → `case ProtocolEvent.RequestRF` — RF request while idle (TUNE button)

Handles an RF request when no auto tune was started from Thetis.

```diff
                 case ProtocolEvent.RequestRF:                               // Protocol has requested RF
                     switch (auto_tuning)
                     {
+                        case AutoTuneState.Idle:          // VA2CST: Hardware TUNE button pressed
+                            auto_tuning = AutoTuneState.Tuning;
+                            tune_timeout = 0;
+                            this.Invoke((Action)(() =>
+                            {
+                                chkTUN.Checked = true;
+                                chkTUN_CheckedChanged(this, EventArgs.Empty);
+                                chkTUN.Text = "AUTO";
+                            }));
+                            break;
+
                         case AutoTuneState.WaitRF:
                             auto_tuning = AutoTuneState.Tuning;
                             chkTUN_CheckedChanged(this, EventArgs.Empty);   // Call CheckedChanged directly as the check flag is already true
```

### 7. IO Board polling loop (`case 1, 4, 7, 10`) — TUNE button detection

Thetis reads `REG_INPUT_PINS` once. When In2 (KEY, bit 2) goes from HIGH to LOW while auto tune is idle, Thetis starts the tune; it keeps the carrier while KEY stays LOW. `key_was_high` requires KEY to have been HIGH first, so nothing happens if the pull-up resistor is missing (KEY floating LOW).

```diff
 
                             if (status == 0)
                             {
-                                if (0 != ioBoard.readRegister(IOBoard.Registers.REG_FAULT))
+                                byte inputPins = (byte)ioBoard.readRegister(IOBoard.Registers.REG_INPUT_PINS);
+
+                                // VA2CST: Detect hardware TUNE button - In2 (KEY) LOW while idle
+                                // key_was_high ensures In2 was HIGH before going LOW (pull-up required)
+                                if ((inputPins & 0x04) == 0 && auto_tuning == AutoTuneState.Idle && key_was_high)
+                                {
+                                    // VA2CST: Hardware TUNE button - start tuning
+                                    auto_tuning = AutoTuneState.WaitRF;
+                                    tune_timeout = 0;
+                                    this.Invoke((Action)(() =>
+                                    {
+                                        chkTUN.Checked = true;
+                                        chkTUN_CheckedChanged(this, EventArgs.Empty);
+                                        chkTUN.Text = "AUTO";
+                                    }));
+                                    auto_tuning = AutoTuneState.Tuning;
+                                }
+                                else if ((inputPins & 0x04) == 0 && auto_tuning == AutoTuneState.Tuning)
+                                {
+                                    // VA2CST: Hardware TUNE in progress - keep RF going while KEY is LOW
+                                    AutoTuningHL2(ProtocolEvent.RequestRF);
+                                }
+                                else if (0 != ioBoard.readRegister(IOBoard.Registers.REG_FAULT))
                                 {
                                     TXInhibit = true;
                                     infoBar.Warning("I/O Board: Fault Code " + ioBoard.readRegister(IOBoard.Registers.REG_FAULT).ToString());
```

### 8. IO Board polling loop — end of `if (status == 0)`

Reuses the value already read, and remembers the KEY state for the next cycle.

```diff
                                     AutoTuningHL2((ProtocolEvent) ioBoard.readRegister(IOBoard.Registers.REG_ANTENNA_TUNER));
                                 }
 
-                                SetupForm.UpdateIOLedStrip(MOX, ioBoard.readRegister(IOBoard.Registers.REG_INPUT_PINS));
+                                SetupForm.UpdateIOLedStrip(MOX, inputPins);
+                                // VA2CST: Update KEY line state for transition detection
+                                key_was_high = (inputPins & 0x04) != 0;
                             }
                             break;
 
```

---

## CATCommands.cs

`Project Files/Source/Console/CAT/CATCommands.cs`

### 1. New methods `ZZTT` and `ZZTY` (placed before `ZZTU`)

`ZZTT1;` starts an auto tune, `ZZTT0;` stops it, `ZZTT;` answers 1 while a tune is in progress. `ZZTY1;` sends the reset/bypass command; `ZZTY;` always answers 0.

*Note: this file mixes LF and CRLF line endings in the original; the original line endings were kept, so only the added lines show as changed.*

```diff
             }
         }
 
+		// VA2CST: Starts (1) or stops (0) an HL2 IO Board auto tune (same as CTRL+TUN), or reads if one is in progress
+		public string ZZTT(string s)
+		{
+			if (s.Length == parser.nSet && (s == "0" || s == "1"))
+			{
+				if (s == "1")
+					console.HL2TunerRequest(false);
+				else
+					console.HL2TunerStop();
+				return "";
+			}
+			else if (s.Length == parser.nGet)
+			{
+				if (console.HL2AutoTuneActive)
+					return "1";
+				else
+					return "0";
+			}
+			else
+			{
+				return parser.Error1;
+			}
+		}
+
+		// VA2CST: Sends the tuner reset/bypass command through the HL2 IO Board (same as SHIFT+TUN). AH-4: pass-thru, LDG: toggles bypass. Set accepts only 1, read always returns 0
+		public string ZZTY(string s)
+		{
+			if (s.Length == parser.nSet && s == "1")
+			{
+				console.HL2TunerRequest(true);
+				return "";
+			}
+			else if (s.Length == parser.nGet)
+			{
+				return "0";
+			}
+			else
+			{
+				return parser.Error1;
+			}
+		}
+
 		// Sets or reads the TUN button on/off status
 		public string ZZTU(string s)
 		{
```

---

## CATParser.cs

`Project Files/Source/Console/CAT/CATParser.cs`

### 1. Command dispatch — `case "ZZTT"` and `case "ZZTY"`

```diff
 				case "ZZTS":
 					rtncmd = cmdlist.ZZTS();
 					break;
+				case "ZZTT":                            // VA2CST: HL2 IO Board auto tune
+					rtncmd = cmdlist.ZZTT(suffix);
+					break;
 				case "ZZTU":
 					rtncmd = cmdlist.ZZTU(suffix);
 					break;
 				case "ZZTV":
                     rtncmd = cmdlist.ZZTV(suffix);
                     break;
+				case "ZZTY":                            // VA2CST: HL2 IO Board tuner reset/bypass
+					rtncmd = cmdlist.ZZTY(suffix);
+					break;
 				case "ZZTX":
 					rtncmd = cmdlist.ZZTX(suffix);
 					break;
```

---

## CATStructs.xml

`Project Files/Source/Console/CAT/CATStructs.xml`

### 1. Description of the two commands (placed before `ZZTU`)

Thetis reads this file at startup from the folder of `Thetis.exe`. Without these entries, `ZZTT` and `ZZTY` are rejected as unknown commands.

```diff
 		<ngetparms>0</ngetparms>
 		<nansparms>1</nansparms>
 	</catstruct>
+	<catstruct code="ZZTT">
+		<desc>HL2 IO Board auto tune, same as CTRL+TUN (VA2CST)</desc>
+		<active>true</active>
+		<nsetparms>1</nsetparms>
+		<ngetparms>0</ngetparms>
+		<nansparms>1</nansparms>
+	</catstruct>
+	<catstruct code="ZZTY">
+		<desc>HL2 IO Board tuner reset/bypass, same as SHIFT+TUN (VA2CST)</desc>
+		<active>true</active>
+		<nsetparms>1</nsetparms>
+		<ngetparms>0</ngetparms>
+		<nansparms>1</nansparms>
+	</catstruct>
 	<catstruct code="ZZTU">
 		<desc>extended TUN status</desc>
 		<active>true</active>
```

---

## Midi2CatCommands.cs

`Project Files/Source/Console/Midi2CatCommands.cs`

### 1. New MIDI methods (after `CWXPTT`)

Thetis links a MIDI command to the method with **the same name** as the enum value in `CatCmdDb.cs`. The test is `msg > 0` (not `== 127`): a controller button sends 127, but a keyboard key sends its velocity (1 to 127), so a key pressed softly must also work. Releasing (0) is ignored.

```diff
             return;
         }
 
+        public void HL2AutoTune(int msg, MidiDevice device)  // VA2CST: HL2 IO Board auto tune via MIDI (same as CTRL+TUN)
+        {
+            if (msg > 0)                                        // VA2CST: Any press (button 127 or key velocity), release (0) is ignored
+                console.HL2TunerRequest(false);
+
+            return;
+        }
+
+        public void HL2TunerResetBypass(int msg, MidiDevice device)  // VA2CST: HL2 IO Board tuner reset/bypass via MIDI (same as SHIFT+TUN)
+        {
+            if (msg > 0)                                        // VA2CST: Any press (button 127 or key velocity), release (0) is ignored
+                console.HL2TunerRequest(true);
+
+            return;
+        }
+
         //MW0LGE_21k9d
         public void ZoomToBandRecall(int msg, MidiDevice device)
         {
```

---

## CatCmdDb.cs

`Project Files/Source/Midi2Cat/Midi2Cat.Data/CatCmdDb.cs`

### 1. MIDI command list — commands 802 and 803

800 and 801 are already used by MI0BOT (`CWXKey`, `CWXPTT`). This file is compiled into **`Midi2Cat.dll`**, not into `Thetis.exe`.

```diff
         [CatCommandAttribute("CWX Key ", ControlType.Button)]  //MI0BOT: Added ability to key via MIDI
         CWXKey = 800,
         [CatCommandAttribute("CWX PTT ", ControlType.Button)]  //MI0BOT: Added ability to PTT via MIDI
-        CWXPTT = 801
+        CWXPTT = 801,
+        [CatCommandAttribute("HL2 Auto Tune", ControlType.Button)]  // VA2CST: HL2 IO Board auto tune, same as CTRL+TUN
+        HL2AutoTune = 802,
+        [CatCommandAttribute("HL2 Tuner Reset/Bypass", ControlType.Button)]  // VA2CST: HL2 IO Board tuner reset/bypass, same as SHIFT+TUN
+        HL2TunerResetBypass = 803
     }
 }// namespace
```

---

*Generated from a line-by-line comparison with the original files of MI0BOT's v2.10.3.15 source code.*
