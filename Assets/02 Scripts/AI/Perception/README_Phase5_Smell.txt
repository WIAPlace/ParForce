UNITY AI PERCEPTION - PHASE 5: SMELL + PERSISTENT SCENT TRAILS
==============================================================

This is a COMPLETE Perception folder based on the Phase 4 Memory package. It includes
all previous core, sight, hearing, stimulus, memory, editor and test files, plus the
Phase 5 smell system. Back up your existing Perception folder, then replace it with
the Perception folder in this archive.

ARCHITECTURE
------------
- AIStimulusManager remains the dispatcher for transient, one-shot stimuli such as sound.
- AIPersistentScentManager is a separate world-level service for persistent scent samples.
- AIScentProfile defines scent identity, intensity, detection radius, lifetime, emission
  cadence, trail point cap and wind influence.
- AIPersistentScentEmitter optionally leaves samples over time as an object moves.
- AISmellSensor is a scheduled polling sensor and reports normalized PerceptionObservation
  events into the existing AIPerceptionMemory pipeline.
- Scent identity is a gameplay string (scentId), not a network identity. It can represent
  Player, Creature, Blood, Chemical, or any project-defined category.

SCENE SETUP
-----------
1. Keep AIPerceptionManager and AIStimulusManager from the previous phases.
2. Add exactly one AIPersistentScentManager to the authoritative world/host scene.
3. Keep AIPerceptionController and AIPerceptionMemory on each AI GameObject.
4. Add AISmellSensor beside the other sensors on AI GameObjects.
5. Create a Smell Sensor Config asset using:
   Assets > Create > Game > AI > Perception > Sensors > Smell Sensor Config
6. Assign that asset to the AISmellSensor inherited Configuration field.
7. Optional: assign a nosePoint transform. Otherwise the AI root position is used.

CREATING SCENT TRAILS
---------------------
1. Create a scent profile using:
   Assets > Create > Game > AI > Perception > Scent Profile
2. Set scentId to a stable gameplay category such as Player, Creature, Blood or Chemical.
3. Set intensity, detectionRadius and trailLifetime.
4. Add AIPersistentScentEmitter to the object that leaves the scent and assign the profile.
5. With emitWhileMoving enabled, it adds a sample when the object moves at least
   minimumMovementDistance and the profile emission interval has elapsed.
6. For event-based emissions (blood drops, a chemical spill, a one-off clue), call:

   AIPersistentScentManager.Instance.AddScentPoint(
       sourceTransform, scentProfile, worldPosition, intensityMultiplier);

The emitter uses its own transform as the source. If it is on a child of an object with
AIPerceptionTarget, the existing memory layer normalizes the observation to that target
root so smell can correlate with sight/hearing.

ENVIRONMENT
-----------
AIPersistentScentManager exposes SetEnvironment(windDirection, windStrength, rainIntensity).
Wind nudges sample positions downwind and increases scent strength on the downwind side.
Rain reduces remaining scent strength. This is intentionally a lightweight gameplay model,
not a fluid or atmospheric simulation. A weather system can call SetEnvironment whenever
its conditions change.

DEBUGGING
---------
- AIPerceptionDebugSettings provides the global master debug switch.
- AISmellSensor has a per-sensor debugEnabled toggle.
- SmellSensorConfig controls range gizmos and detection debug lines.
- AIPersistentScentManager has per-manager debugEnabled, drawTrailPoints and drawWind.
- Select the manager in Scene view to see live scent samples and wind direction.
- AISmellSensor Inspector shows live sample counts, strongest scent, confidence, source,
  sample position and trail direction.
- The manager Inspector shows active trail points and current environment values.

TESTING
-------
1. Add AISmellSensorTestRunner to a test GameObject.
2. Assign a test AIScentProfile.
3. Use the component context menu "Emit Test Scent Point" to add a sample.
4. Move an AI with AISmellSensor within the profile radius and inspect its runtime Inspector.
5. Use "Apply Test Wind and Rain" to test environmental modifiers.
6. Use "Clear All Scent Trails" to reset the scene.
7. Test expiration by waiting beyond trailLifetime; test fading by inspecting confidence
   at increasing distances and as the sample ages.
8. Test scent filtering by setting SmellSensorConfig.scentIdFilter to a matching or
   non-matching scentId.
9. Configure Scent Freshness on SmellSensorConfig:
   - maximumScentAge is the hard cutoff; set it to 0 to disable the hard cutoff.
   - preferredScentAge is the age window that receives full freshness.
   - freshnessFalloff controls how quickly older samples lose freshness.
   - freshnessPriority blends freshness into confidence (0 = strength only, 1 = strongest
     preference for fresh samples).
   - minimumFreshness rejects samples below the freshness threshold.
10. In Play Mode, inspect AISmellSensor's Strongest Sample Age and Strongest Freshness.
    The trail-gradient probes use the same age filtering and freshness weighting, so the
    AI is less likely to follow an older, stronger section when a newer trail is available.

LIMITATIONS / INTENTIONAL SCOPE
-------------------------------
- Scent is represented as persistent discrete trail samples, not a continuous volume.
- Trail points are queried by a simple range scan. This is appropriate for the current
  small co-op scale; a spatial index can be added if profiling shows a need.
- Wind and rain are simplified deterministic modifiers. Terrain blocking, indoor airflow,
  vertical stratification and material absorption are not modeled yet.
- Trail direction is estimated by probing the local scent field in six directions, with a
  fallback toward the strongest known sample and a small wind contribution. Probes apply
  the sensor's age cutoff and freshness weighting. It is a lightweight cue, not a full
  navigation/path reconstruction; age preference is not a guarantee of route reconstruction
  at intersections where trails overlap.
- Source IDs are Unity runtime instance IDs for local correlation only. Stable network
  identity and authoritative replication remain part of the later networking integration.
- Run scent emission and AI perception on the authoritative host/server in multiplayer.
  This phase does not add network transport.
