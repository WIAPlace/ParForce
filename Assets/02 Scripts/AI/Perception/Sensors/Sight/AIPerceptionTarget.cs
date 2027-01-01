using System.Collections.Generic;
using Unity.Netcode;
using Unity.Services.Matchmaker.Models;
using Unity.VisualScripting;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Marker component for objects that can be detected by perception sensors.</summary>
    [DisallowMultipleComponent]
    public sealed class AIPerceptionTarget : NetworkBehaviour
    {
        private string targetId;
        [SerializeField] private Transform aimPoint;
        public List<Transform> observers = new List<Transform>(20);

        public string TargetId => string.IsNullOrWhiteSpace(targetId) ? gameObject.GetInstanceID().ToString() : targetId;
        public Transform AimPoint => aimPoint != null ? aimPoint : transform;

        private void OnValidate()
        {
            if (aimPoint == null) aimPoint = transform;
        }

        public override void OnNetworkSpawn()
        {
            if(!IsServer) return;
            AIPerceptionManager.Instance.RegisterTarget(this.gameObject,this);
        }
        public override void OnNetworkDespawn()
        {
            if(!IsServer) return;
            AIPerceptionManager.Instance.UnregisterTarget(this.gameObject);
        }

        public void ClearObservers()
        {
            observers.Clear();
        }

        public void AddObserver(Transform observer)
        {
            if(!observers.Contains(observer))observers.Add(observer);
        }

        public void RemoveObserver(Transform observer)
        {
            if(observers.Contains(observer))observers.Remove(observer);
        }
    }
}
