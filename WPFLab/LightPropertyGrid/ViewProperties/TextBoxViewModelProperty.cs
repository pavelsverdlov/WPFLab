using System;

namespace WPFLab.LightPropertyGrid.ViewProperties {
    sealed class TextBoxViewModelProperty : ViewModelStringProperty {
        public TextBoxViewModelProperty(string prName, string val, Action<string> change, IViewPropertyValidator validator)
            : base(prName, val, change, validator) { }
    }
}
