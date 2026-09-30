namespace SlimeyGarden.Utilities
{
    using System;
    using System.Collections.Generic;
    using Unity.Collections.Tests.CoreCLR.TestJobs;
    using Unity.Services.Core;
    using UnityEngine;

    public static class VitalComponents
    {
        [SerializeField] public static Dictionary<Type, object> services = new();

        public static void Register<T>(T service) where T : class
        {
            services[typeof(T)] = service;
        }

        public static T Get<T>() where T : class
        {
            if (services.TryGetValue(typeof(T), out var service))
                return service as T;

            Debug.LogError($"Component of type {typeof(T)} not registered!");
            return null;
        }
    }

}