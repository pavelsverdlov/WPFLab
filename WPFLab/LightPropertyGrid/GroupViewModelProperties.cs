using System;

using WPFLab.LightPropertyGrid.ViewProperties;

namespace WPFLab.LightPropertyGrid {
    /*
     * Usage example
      
     
     

     */

    public class GroupViewModelProperties<TClass> : GroupViewModelProperties
        where TClass : class, IViewModelProxy {
        public TClass Value { get; }
        public GroupViewModelProperties(TClass _class, string title) : base(title, _class) {
            ArgumentNullException.ThrowIfNull(_class);
            Value = _class;
        }
    }
}
