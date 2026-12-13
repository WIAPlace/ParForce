AI PERCEPTION FRAMEWORK - PHASE 4: PERCEPTION MEMORY
===================================================

CONTENTS
--------
This is a complete integrated Perception folder based on the Phase 3 Hearing package.
It preserves the core scheduler, sight sensor, hearing/stimulus system and prior debug
features, and adds an AI-owned memory layer.

NEW FILES
---------
Core/IPerceptionObservationSource.cs
Core/PerceptionAwarenessState.cs
Core/PerceptionMemorySettings.cs
Core/PerceptionMemoryRecord.cs
Core/AIPerceptionMemory.cs
Editor/AIPerceptionMemoryEditor.cs
Tests/AIPerceptionMemoryTestRunner.cs

WHAT MEMORY DOES
----------------
- Receives normalized observations from sight and hearing through a small observation-source interface.
- Correlates observations that refer to the same Transform, so a target seen and heard is one memory record.
- Stores last-known position, last detected time, confidence, suspicion, latest perception type,
  currently-detected state, awareness state and the number of distinct perception types observed.
- Confidence and suspicion decay over time.
- A target remains currently detected for a configurable grace period after its latest observation.
  This accommodates scheduled sight scans and brief event-driven hearing stimuli.
- Records expire after the configured memory duration.
- Awareness is derived from the greater of confidence and suspicion using configurable thresholds:
  Unaware, Suspicious, Investigating, Alerted, CombatReady.

ARCHITECTURE
------------
AIPerceptionMemory is optional and belongs on the same GameObject as AIPerceptionController.
The controller discovers observation sources and connects them to memory. Sensors remain responsible
only for sensing and publishing observations. Memory does not depend on GOAP, NGO, or gameplay state.
The framework remains suitable for host-authoritative execution; do not add this component to
non-authoritative client AI instances if only the host should run perception.

INSTALLATION
------------
1. Back up your existing Perception folder.
2. Replace it with the Perception folder in this ZIP.
3. Keep AIPerceptionManager and AIStimulusManager in the authoritative scene as in Phase 3.
4. On each AI GameObject, keep AIPerceptionController and the desired sensor components.
5. Add AIPerceptionMemory to the same AI GameObject.
6. Create a settings asset: Assets > Create > Game > AI > Perception > Memory Settings.
7. Assign the settings asset to AIPerceptionMemory. If left empty, built-in runtime defaults are used.
8. Add AIPerceptionMemoryTestRunner temporarily for context-menu tests.

DEBUGGING
---------
- AIPerceptionMemory has a custom Inspector showing live records, confidence, suspicion,
  awareness, current detection and last-known position.
- Select the AI in the Scene view to see last-known-position markers and lines.
- AIPerceptionDebugSettings remains the master visualization switch.
- AIPerceptionMemory has local debug and gizmo toggles; PerceptionMemorySettings controls
  memory gizmo visibility and radius.
- Test runner context menu: Memory Tests/Run Observation And Correlation Test,
  Inject Sight Observation, Log Current Memory, Clear Memory.

TUNING NOTES
------------
- memoryDuration controls how long a record survives after its last observation.
- confidenceDecayPerSecond controls confidence decay.
- currentDetectionGracePeriod controls how long an observation counts as current.
- suspicionGainMultiplier controls how much each accepted observation adds to suspicion.
- suspicionDecayPerSecond controls suspicion decay.
- Awareness thresholds are normalized 0..1 values and are gameplay signals, not hard-coded AI actions.

IMPORTANT LIMITATIONS
---------------------
- Source correlation uses the observed Transform's Unity instance ID at runtime. It is intentionally
  not a network identity and must not be serialized or sent over NGO. A future networking adapter
  should translate to a compact network entity ID.
- If an observation has no Source Transform, its SourceId is used as the fallback key.
- DistinctSensorCount currently counts distinct PerceptionType values, not multiple sensor instances
  of the same type.
- Confidence aggregation currently retains the strongest recent confidence and then decays it;
  it does not maintain a separate confidence curve per sensor.
- Hearing is a transient event, so the grace period is used to avoid a one-frame current-detection flag.
- Awareness states are derived only; they do not trigger investigation, combat, or GOAP actions.
- The memory layer does not yet include persistence across save/load, threat classification,
  team/faction filtering, or network replication.

TEST PLAN
---------
1. Enter Play Mode and confirm AIPerceptionController initializes.
2. Confirm sight and hearing observations appear in the memory Inspector.
3. Use Run Observation And Correlation Test. It should report one record with two perception types.
4. Use Log Current Memory and inspect confidence, suspicion, awareness and last-known position.
5. Stop observing a target and verify Currently Detected clears after the grace period.
6. Verify confidence/suspicion decay and the record expires after memoryDuration.
7. Toggle AIPerceptionDebugSettings.DebugEnabled off and confirm perception gizmos/debug lines are suppressed.

COMPATIBILITY / VALIDATION
--------------------------
Namespace: Game.AI.Perception
Unity target: Unity 6.x
No external packages added.
The ZIP contains the complete Perception folder, not only the new Phase 4 files.
