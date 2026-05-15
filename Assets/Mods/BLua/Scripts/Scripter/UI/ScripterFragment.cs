using Timberborn.BaseComponentSystem;
using Timberborn.CoreUI;
using Timberborn.EntityPanelSystem;
using UnityEngine.UIElements;

namespace Mods.BLua.Scripts.Scripter.UI
{
    public class ScripterFragment : IEntityPanelFragment
    {
      private readonly VisualElementLoader _visualElementLoader;
        private VisualElement _root;
        
        private Label _errorLabel;
        private Scripter _relay;
        private TextField _textField;

        private VisualElement _inputsContainer;
        private ScripterSpec _scripterSpec;


        public ScripterFragment(
          VisualElementLoader visualElementLoader)
        {
          _visualElementLoader = visualElementLoader;
        }

        public VisualElement InitializeFragment()
        {
          _root = _visualElementLoader.LoadVisualElement("Game/EntityPanel/ScripterFragment");
          _textField = _root.Q<TextField>("Code", (string) null);
          _textField.RegisterValueChangedCallback(OnTextFieldChanged);
          _errorLabel = _root.Q<Label>("ModeDescription", (string) null);
          
          _root.ToggleDisplayStyle(false);
          return _root;
        }

        private void OnTextFieldChanged(ChangeEvent<string> evt)
        {
          _relay?.SetTextInput(evt.newValue);
        }

        public void ShowFragment(BaseComponent entity)
        {
          _relay = entity.GetComponent<Scripter>();
          _scripterSpec = entity.GetComponent<ScripterSpec>();
          
          _root.ToggleDisplayStyle(true);
          _textField.SetEnabled(true);
        }
        
        public void UpdateFragment()
        {
          if (!(bool) (BaseComponent) _relay)
            return;

          _root.ToggleDisplayStyle(true);
          if (_textField != null)
          {
            _textField.value = _relay.TextInput;
          }

          if (_scripterSpec == null) return;
          _errorLabel.text = _scripterSpec.Text;
        }

        public void ClearFragment()
        {
          _textField.UnregisterValueChangedCallback(OnTextFieldChanged);
          _textField.value = "";
          _textField.RegisterValueChangedCallback(OnTextFieldChanged);
          _textField.SetEnabled(false);
          _relay = null;
          _root.ToggleDisplayStyle(false);
        }
        
        
    }
}