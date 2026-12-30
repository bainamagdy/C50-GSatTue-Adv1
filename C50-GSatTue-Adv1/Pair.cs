using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_Adv1
{
    internal class Pair<T1,T2>
    {
        #region Q3
        //What are multiple type parameters
        //when class accept more than one type parameter 


        #endregion

        public Pair(T1 first , T2 second)
        {
            First = first;
            Second = second;

        }
        public T1 First { get; set; }
        public T2 Second { get; set; }


    }
}
