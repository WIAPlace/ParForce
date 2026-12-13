SIGHT RUNTIME DEBUGGER UPDATE
=============================

This package is the complete Perception folder based on the uploaded Perception.zip,
with the sight initialization and runtime diagnostics corrected/added.

IMPORTANT FIX
-------------
AISightSensor now overrides AIPerceptionSensorBase.OnSensorInitialize().
The uploaded version had a private InitializeSightSensor() method that was never called.
As a result, its non-alloc overlap buffer remained null and detection returned immediately.
This update fixes that lifecycle mismatch.

RUNTIME DEBUGGER
----------------
Select the AI GameObject containing AISightSensor.

In Play Mode, the AISightSensor Inspector displays:
- Active/inactive sensor state
- Number of detection passes
- Number of colliders returned by the latest overlap scan
- Number of currently detected targets
- Last scan timestamp
- Candidate list from the latest scan
- Target name and Unity instance ID
- Primary / peripheral / outside-FOV classification
- Distance
- Line-of-sight result
- Confidence percentage and progress bar
- Select Target button

SCENE VIEW
----------
Select the AI GameObject and enable Gizmos.
- Green wire FOV: primary vision
- Amber wire FOV: peripheral vision
- Green marker/ray: detected in primary vision
- Yellow marker/ray: detected in peripheral vision
- Red marker/ray: candidate blocked by an obstruction
- Orange marker: candidate in FOV but not detected due to confidence threshold

DEBUG TOGGLES
-------------
- AISightSensor.debugEnabled: per-sensor master.
- AIPerceptionDebugSettings.debugEnabled: optional scene-wide master.
- SightSensorConfig.drawDebug: config-level master.
- drawPeripheral, drawLineOfSight, drawRejectedCandidates: individual visual controls.

The debug candidate list is populated during actual scheduled detection scans.
If no candidates appear, check:
1. AIPerceptionManager exists and is active.
2. AIPerceptionController and AISightSensor are on the same active GameObject.
3. The controller initialized and the sensor is enabled.
4. SightSensorConfig is assigned.
5. Targets have AIPerceptionTarget and at least one Collider.
6. Target collider layers are included in targetLayers.
7. The target is inside the maximum configured scan range.

LOS FILTERING
-------------
Raycasts ignore colliders belonging to the target and the sensing AI itself.
Other colliders in obstructionLayers block visibility.

SOURCE ID
----------
PerceptionObservation.SourceId remains a Unity instance ID (int), consistent
with the existing PerceptionObservation definition in the uploaded project.
It is runtime-local and must not be used as a persistent/network identity.

IMPORT
------
Replace/merge the existing Perception folder with this package's Perception folder.
This archive includes the existing core, scheduler, sensors, tests, debug settings,
editor code, and existing .meta files from the uploaded archive.
No additional Phase 1 package is required.
