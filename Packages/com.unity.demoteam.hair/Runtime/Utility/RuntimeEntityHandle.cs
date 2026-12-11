using System;
using System.Collections.Generic;
using UnityEngine;

namespace Unity.DemoTeam.Hair
{
    /// <summary>
    /// Maps Unity EntityIds to compact, package-local handles.
    /// These ints preserve the package's existing CPU/GPU data layouts; they are not
    /// truncated EntityIds. The full EntityId is used as the dictionary identity key.
    /// </summary>
    internal static class RuntimeEntityHandle
    {
#if UNITY_6000_7_OR_NEWER
        static readonly Dictionary<EntityId, int> s_handles = new Dictionary<EntityId, int>();
        static int s_nextHandle = 1;

        public static int Get(UnityEngine.Object target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            var entityId = target.GetEntityId();

            if (s_handles.TryGetValue(entityId, out var handle))
                return handle;

            if (s_nextHandle == int.MaxValue)
                throw new InvalidOperationException("Demo Team Hair exhausted its runtime entity handles.");

            handle = s_nextHandle++;
            s_handles.Add(entityId, handle);
            return handle;
        }
#else
        public static int Get(UnityEngine.Object target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            return target.GetInstanceID();
        }
#endif
    }
}
