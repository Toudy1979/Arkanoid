using UnityEngine;

namespace McpUnity.Utils
{
    internal static class InstanceIdHelper
    {
        public static int GetInstanceId(this UnityEngine.Object obj)
        {
            EntityId entityId = obj.GetEntityId();
            ulong raw = EntityId.ToULong(entityId);
            return unchecked((int)(raw & 0xFFFFFFFF));
        }
    }
}
