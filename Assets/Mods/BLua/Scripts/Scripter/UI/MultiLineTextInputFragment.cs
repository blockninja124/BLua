using System;
using Timberborn.BaseComponentSystem;
using Timberborn.CoreUI;
using Timberborn.EntityPanelSystem;
using UnityEngine.UIElements;

namespace Mods.BLua.Scripts.Scripter.UI
{
    public class MultiLineTextInputFragment : IEntityPanelFragment
    {
        private readonly VisualElementLoader _visualElementLoader;
        private VisualElement _root;
        private TextField _textField;
        private MultiLineTextComponent _component;
        private EventCallback<ChangeEvent<string>> _valueChangedCallback;

        public MultiLineTextInputFragment(VisualElementLoader visualElementLoader)
        {
            _visualElementLoader = visualElementLoader;
        }

        public VisualElement InitializeFragment()
        {
            _root = new VisualElement();
            _textField = new TextField();
            _textField.multiline = true;
            _textField.style.flexGrow = 1;
            _textField.style.minHeight = 100;
            _root.Add(_textField);
            _root.ToggleDisplayStyle(false);
            return _root;
        }

        public void ShowFragment(BaseComponent entity)
        {
            if (!entity.TryGetComponent<MultiLineTextComponent>(out _component))
                return;
            _root.ToggleDisplayStyle(true);
            _textField.value = _component.Text;
            _valueChangedCallback = evt => _component.SetText(evt.newValue);
            _textField.RegisterValueChangedCallback(_valueChangedCallback);
        }

        public void UpdateFragment()
        {
            // Update if needed
        }

        public void ClearFragment()
        {
            if (_valueChangedCallback != null)
            {
                _textField.UnregisterValueChangedCallback(_valueChangedCallback);
                _valueChangedCallback = null;
            }
            _component = null;
            _root.ToggleDisplayStyle(false);
        }
    }
}