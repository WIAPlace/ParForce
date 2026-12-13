using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>
    /// Central polling scheduler. It spreads due sensors across frames using
    /// a task-count cap and an optional wall-clock budget.
    /// </summary>
    public sealed class PerceptionScheduler
    {
        private readonly List<PerceptionTask> tasks = new List<PerceptionTask>();
        private long nextRegistrationOrder;

        public int RegisteredSensorCount => tasks.Count;

        public void Register(IAIPerceptionSensor sensor, double now, float initialOffset)
        {
            if (sensor == null || Contains(sensor))
                return;

            double firstRun = now + Math.Max(0f, initialOffset);
            tasks.Add(new PerceptionTask(sensor, firstRun, nextRegistrationOrder++));
        }

        public void Unregister(IAIPerceptionSensor sensor)
        {
            if (sensor == null)
                return;

            for (int i = tasks.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(tasks[i].Sensor, sensor))
                    tasks.RemoveAt(i);
            }
        }

        public void Clear()
        {
            tasks.Clear();
        }

        public int ProcessFrame(
            double now,
            int maxTasksPerFrame,
            float budgetMilliseconds,
            Action<IAIPerceptionSensor> execute)
        {
            if (execute == null || maxTasksPerFrame <= 0)
                return 0;

            float budgetMs = Mathf.Max(0f, budgetMilliseconds);
            float startRealtime = Time.realtimeSinceStartup;
            int processed = 0;

            while (processed < maxTasksPerFrame)
            {
                PerceptionTask task = FindNextDueTask(now);
                if (task == null)
                    break;

                // A zero budget means unlimited time, still bounded by task count.
                if (budgetMs > 0f &&
                    processed > 0 &&
                    (Time.realtimeSinceStartup - startRealtime) * 1000f >= budgetMs)
                {
                    break;
                }

                float interval = Mathf.Max(0.01f, task.Sensor.UpdateInterval);
                task.NextExecutionTime = now + interval;

                if (task.Sensor.IsEnabled)
                    execute(task.Sensor);

                processed++;
            }

            return processed;
        }

        private PerceptionTask FindNextDueTask(double now)
        {
            PerceptionTask best = null;

            for (int i = tasks.Count - 1; i >= 0; i--)
            {
                PerceptionTask candidate = tasks[i];

                if (candidate.Sensor == null ||
                    !candidate.Sensor.IsInitialized ||
                    !IsUnityObjectAlive(candidate.Sensor))
                {
                    tasks.RemoveAt(i);
                    continue;
                }

                if (!candidate.Sensor.IsEnabled || candidate.NextExecutionTime > now)
                    continue;

                if (best == null ||
                    candidate.Sensor.Priority < best.Sensor.Priority ||
                    (candidate.Sensor.Priority == best.Sensor.Priority &&
                     candidate.NextExecutionTime < best.NextExecutionTime) ||
                    (candidate.Sensor.Priority == best.Sensor.Priority &&
                     Math.Abs(candidate.NextExecutionTime - best.NextExecutionTime) < 0.0001 &&
                     candidate.RegistrationOrder < best.RegistrationOrder))
                {
                    best = candidate;
                }
            }

            return best;
        }

        private bool Contains(IAIPerceptionSensor sensor)
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                if (ReferenceEquals(tasks[i].Sensor, sensor))
                    return true;
            }

            return false;
        }

        private static bool IsUnityObjectAlive(IAIPerceptionSensor sensor)
        {
            // Sensors in this framework are expected to be MonoBehaviours.
            return !(sensor is UnityEngine.Object unityObject) || unityObject != null;
        }
    }
}
