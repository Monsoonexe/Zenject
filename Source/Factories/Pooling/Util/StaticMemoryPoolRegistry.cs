using ModestTree;
using System;
using System.Collections.Generic;

namespace Zenject
{
#if UNITY_EDITOR
    /// <summary>
    /// Marks pools that outlive play mode when domain reload is off.
    /// </summary>
    internal interface IStaticMemoryPool
    {
        void Clear();
    }

    public static class StaticMemoryPoolRegistry
    {
        public static event Action<IMemoryPool> PoolAdded = delegate { };
        public static event Action<IMemoryPool> PoolRemoved = delegate { };

        private static readonly List<IMemoryPool> _pools = new List<IMemoryPool>();

        public static IEnumerable<IMemoryPool> Pools
        {
            get { return _pools; }
        }

        public static void Add(IMemoryPool memoryPool)
        {
            _pools.Add(memoryPool);
            PoolAdded(memoryPool);
        }

        public static void Remove(IMemoryPool memoryPool)
        {
            _pools.RemoveWithConfirm(memoryPool);
            PoolRemoved(memoryPool);
        }

        /// <summary>
        /// Lives here because Unity does not run <see cref="UnityEngine.RuntimeInitializeOnLoadMethodAttribute"/> in generic classes, such as <see cref="ListPool{T}"/>.
        /// </summary>
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticValues()
        {
            foreach (IMemoryPool pool in _pools)
            {
                // pools owned by a container are skipped, since clearing them would touch destroyed objects
                if (pool is IStaticMemoryPool staticPool)
                {
                    staticPool.Clear();
                }
            }
        }
    }
#endif
}
