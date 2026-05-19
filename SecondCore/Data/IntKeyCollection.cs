using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    public class IntKeyCollection<T>: KeyedCollection<int, T>
    {
        private Func<T, int> m_IdCreater;
        public IntKeyCollection(Func<T,int> idCreater)
        {
            m_IdCreater = idCreater ?? throw new ArgumentNullException(nameof(idCreater));
        }
        public void NotifyNameChange(T a, int newId)
        {
            this.ChangeItemKey(a, newId);
        }
        protected override int GetKeyForItem(T item)
        {
            return m_IdCreater.Invoke(item);
        }
        public bool TryGetValue(int key, out T value)
        {
            value = default(T);
            if (Dictionary == null)
                return false;
            return Dictionary.TryGetValue(key, out value);
        }
    }
}
