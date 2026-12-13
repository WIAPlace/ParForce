UNITY AI PERCEPTION - PHASE 3: HEARING + STIMULUS DISPATCH
==========================================================

This archive is a COMPLETE Perception folder built from the uploaded working
Perception.zip. It includes the existing Phase 1/2 core and sight files plus
the Phase 3 hearing/stimulus files. Replace the existing Perception folder
with this one after backing it up. Do not merge this over unrelated systems.

ARCHITECTURE
------------
- AIPerceptionManager + PerceptionScheduler: scheduled/polling sensors such as sight.
- AIStimulusManager: event-driven stimulus distribution.
- StimulusSpatialGrid: spatially filters receivers around each emitted event.
- AIHearingSensor: event-driven receiver; it is not added to the polling scheduler.
- AIStimulusEmitter: optional reusable component backed by AIStimulusProfile.
- AIPerceptionController: discovers both scheduled sensors and event-driven receivers.

IMPORTANT CONFIGURATION CLEANUP
-------------------------------
There is now ONE configuration reference on AIPerceptionSensorBase.
AISightSensor uses that inherited reference cast to SightSensorConfig.
AIHearingSensor has one HearingSensorConfig reference because it is an event-driven
receiver rather than an AIPerceptionSensorBase polling sensor.

SCENE SETUP
-----------
1. Add AIPerceptionManager to the authoritative scene (keep existing setup).
2. Add AIStimulusManager to the same authoritative scene.
3. Keep AIPerceptionController on each AI GameObject.
4. Add AIHearingSensor to the same AI GameObject.
5. Create a Hearing Sensor Config asset and assign it to AIHearingSensor.
6. The controller discovers and registers the hearing receiver automatically.
7. Ensure the AI has an ear position (optional earPoint; otherwise root position).

EMITTING A SOUND
----------------
Option A - Direct API from gameplay code:

    AIStimulusManager.Instance.EmitSound(
        transform,
        transform.position,
        1.0f,  // normalized intensity
        25.0f  // radius in world units
    );

Option B - Reusable emitter:
1. Create an AI Stimulus Profile asset.
2. Set Type = Sound, Intensity, and Radius.
3. Add AIStimulusEmitter to a door, weapon, footstep source, etc.
4. Assign the profile.
5. Call emitter.Emit() when the event happens.

Option C - Manual test:
1. Add AIHearingSensorTestRunner to an empty GameObject.
2. Set test intensity/radius.
3. Enter Play Mode.
4. Open its component context menu and select "Emit Test Sound".

HEARING BEHAVIOR
----------------
- Events are delivered only to receivers within the emitted stimulus radius.
- HearingSensorConfig.hearingRange provides an additional receiver-side cap.
- Confidence = stimulus intensity * distance falloff * sensitivity * occlusion multiplier.
- Confidence must meet minimumConfidence to produce ObservationProduced.
- An obstruction in obstructionLayers reduces sound by obstructedSoundMultiplier.
  This is a simple one-hit dampening model, not full acoustic simulation.
- Stimuli are transient; persistent sound investigation/memory is a later phase.
- Hearing only currently accepts AIStimulusType.Sound.

DEBUGGING
---------
- Add AIPerceptionDebugSettings to the scene for a global debug visualization switch.
- AIHearingSensor has per-sensor debugEnabled.
- HearingSensorConfig has drawDebug, drawHearingRange, drawReceivedStimuli.
- Select an AI in Scene view to see hearing radius and recent received stimulus markers.
- The AIHearingSensor Inspector shows recent stimulus entries, distance, intensity,
  confidence, and whether the sound was obstructed or accepted.

TESTING
-------
- Existing AISightSensorTestRunner remains included.
- AIHearingSensorTestRunner emits manual sound stimuli and logs dispatch count.
- Inspect AIHearingSensor in Play Mode to see whether a stimulus was received and accepted.
- Test clear path vs. wall between emitter and AI.
- Test below-threshold intensity and beyond-range sound.
- Test two AI receivers at different distances.

LIMITATIONS / INTENTIONAL SCOPE
-------------------------------
- This phase provides centralized transient stimulus dispatch and hearing.
- Spatial grid is rebuilt per emitted event to account for moving receivers. This is
  suitable for the current co-op scale and can be optimized if profiling requires it.
- The obstruction model applies a single configurable multiplier if any obstruction
  collider is found along the sound path. It is not material-based or multi-wall audio.
- No network transport is included. Emit stimuli and run perception on the authoritative
  host/server; replicate resulting AI state through the future networking adapter.
- No memory or GOAP behavior is included yet; observations are exposed through events.
