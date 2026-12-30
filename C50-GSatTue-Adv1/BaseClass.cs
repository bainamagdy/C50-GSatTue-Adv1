using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_Adv1
{
    //an example  of base class constrain

    public class BaseClass
    {
        public int Id { get; set; }
    }
    public class ChildClass<T> where T: BaseClass
    {

    }
    #region Q12
    //Q12: How do you apply multiple constraints? Write an example.
    /*
     *    public class BaseClass
    {
        public int Id { get; set; }
    }
    public class ChildClass<T> where T: BaseClass,IInterface,new()
    {

    }
     */

    #endregion
}
