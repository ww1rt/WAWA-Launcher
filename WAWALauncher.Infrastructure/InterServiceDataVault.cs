using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Infrastructure
{
    public class InterServiceDataVault : IInterServiceDataVault
    {
        private readonly ConcurrentDictionary<Type, object> _vault = new();

        public T? GetData<T>() where T : class
        {
            _vault.TryGetValue(typeof(T), out var value);
            return value as T;
        }

        public void PutData<T>(T data) where T : class
        {
            _vault[typeof(T)] = data;
        }

        public void Clear<T>() where T : class
        {
            _vault.TryRemove(typeof(T), out _);
        }
    }
}
