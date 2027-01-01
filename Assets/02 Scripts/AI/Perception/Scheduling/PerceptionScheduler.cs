using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Central scheduler; gathers due work in one scan then sorts only due tasks.</summary>
    public sealed class PerceptionScheduler
    {
        private readonly List<PerceptionTask> tasks = new List<PerceptionTask>();
        private readonly List<PerceptionTask> due = new List<PerceptionTask>(32);
        private long nextRegistrationOrder;
        public int RegisteredSensorCount => tasks.Count;
        public int LastDueTaskCount { get; private set; }
        public int LastProcessedTaskCount { get; private set; }
        public long TotalProcessedTaskCount { get; private set; }
        public float LastFrameMilliseconds { get; private set; }
        public void Register(IAIPerceptionSensor sensor, double now, float initialOffset)
        { if (sensor == null || Contains(sensor)) return; tasks.Add(new PerceptionTask(sensor, now + Math.Max(0f, initialOffset), nextRegistrationOrder++)); }
        public void Unregister(IAIPerceptionSensor sensor)
        { if (sensor == null) return; for (int i=tasks.Count-1;i>=0;i--) if (ReferenceEquals(tasks[i].Sensor,sensor)) tasks.RemoveAt(i); }
        public void Clear() { tasks.Clear(); due.Clear(); }

        public int ProcessFrame(double now, int maxTasksPerFrame, float budgetMilliseconds, Action<IAIPerceptionSensor> execute)
        {
            LastProcessedTaskCount = 0; if (execute == null || maxTasksPerFrame <= 0) return 0;
            due.Clear();
            for (int i=tasks.Count-1;i>=0;i--)
            {
                PerceptionTask task=tasks[i];
                if (task.Sensor == null || !task.Sensor.IsInitialized || !IsUnityObjectAlive(task.Sensor)) { tasks.RemoveAt(i); continue; }
                if (task.Sensor.IsEnabled && task.NextExecutionTime <= now) due.Add(task);
            }
            LastDueTaskCount = due.Count; due.Sort(CompareTasks);
            float start=Time.realtimeSinceStartup; float budget=Mathf.Max(0f,budgetMilliseconds);
            int count=Mathf.Min(maxTasksPerFrame,due.Count);
            for (int i=0;i<count;i++)
            {
                if (budget>0f && i>0 && (Time.realtimeSinceStartup-start)*1000f>=budget) break;
                PerceptionTask task=due[i]; float interval=Mathf.Max(0.01f,task.Sensor.UpdateInterval);
                task.NextExecutionTime=now+interval; execute(task.Sensor); LastProcessedTaskCount++; TotalProcessedTaskCount++;
            }
            LastFrameMilliseconds = (Time.realtimeSinceStartup - start) * 1000f;
            return LastProcessedTaskCount;
        }

        private static int CompareTasks(PerceptionTask a, PerceptionTask b)
        {
            int priority=a.Sensor.Priority.CompareTo(b.Sensor.Priority); if(priority!=0)return priority;
            int time=a.NextExecutionTime.CompareTo(b.NextExecutionTime); if(time!=0)return time;
            return a.RegistrationOrder.CompareTo(b.RegistrationOrder);
        }
        
        private bool Contains(IAIPerceptionSensor sensor)
        { for(int i=0;i<tasks.Count;i++) if(ReferenceEquals(tasks[i].Sensor,sensor)) return true; return false; }

        private static bool IsUnityObjectAlive(IAIPerceptionSensor sensor) => !(sensor is UnityEngine.Object unityObject) || unityObject != null;
    }
}
