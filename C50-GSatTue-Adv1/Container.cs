using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_Adv1
{
    public class Container<T>
    {
        #region Q2
        //Q2: Write a generic class Container<T> with Add and Get methods.

         private List<T> items = new List<T>();
        public T Get(int id)
        {
            
            return items[id];
        }
        public void Add(T t1)
        {
            items.Add(t1);

        }
        #endregion
    }
}
