using System;
using System.Collections.Generic;
using Timberborn.Automation;
using Timberborn.AutomationBuildings;
using Timberborn.AutomationBuildingsUI;
using Timberborn.AutomationUI;
using Timberborn.BaseComponentSystem;
using Timberborn.CoreUI;
using Timberborn.DropdownSystem;
using Timberborn.EntityPanelSystem;
using UnityEngine.UIElements;

namespace Mods.BLua.Scripts.Scripter.UI
{
    public class ScripterFragment : IEntityPanelFragment
    {
        public static readonly string RelayModeLocKeyPrefix = "Building.Relay.Mode.";
        public readonly VisualElementLoader _visualElementLoader;
        public readonly DropdownItemsSetter _dropdownItemsSetter;
        public readonly EnumDropdownProviderFactory _enumDropdownProviderFactory;
        public readonly TransmitterSelectorInitializer _transmitterSelectorInitializer;
        public readonly RelayModeDescriptions _relayModeDescriptions;
        public EnumDropdownProvider<RelayMode> _modeDropdownProvider;
        public TransmitterSelector _inputASelector;
        public TransmitterSelector _inputBSelector;
        public VisualElement _root;
        public Dropdown _modeDropdown;
        public Label _modeDescription;
        public Scripter _relay;
        public bool _showInputB;
        public Automator _lastInputB;
        public TextField _textField;
        
        private VisualElement _inputsContainer;
        private readonly List<TransmitterSelector> _inputSelectors = new();

        
        public ScripterFragment(
          VisualElementLoader visualElementLoader,
          DropdownItemsSetter dropdownItemsSetter,
          EnumDropdownProviderFactory enumDropdownProviderFactory,
          TransmitterSelectorInitializer transmitterSelectorInitializer,
          RelayModeDescriptions relayModeDescriptions)
        {
          this._visualElementLoader = visualElementLoader;
          this._dropdownItemsSetter = dropdownItemsSetter;
          this._enumDropdownProviderFactory = enumDropdownProviderFactory;
          this._transmitterSelectorInitializer = transmitterSelectorInitializer;
          this._relayModeDescriptions = relayModeDescriptions;
        }

        public VisualElement InitializeFragment()
        {
          for (int i = 0; i < 4; i++)
          {
            this._inputSelectors.Add(new TransmitterSelector());
          }

          this._inputsContainer = this._root.Q<VisualElement>("InputsContainer", (string) null);

          
          this._root = this._visualElementLoader.LoadVisualElement("Game/EntityPanel/ScripterFragment");
          this._textField = this._root.Q<TextField>("Code", (string) null);
          this._modeDropdown = this._root.Q<Dropdown>("Mode", (string) null);
          this._modeDropdownProvider = this._enumDropdownProviderFactory.CreateLocalized<RelayMode>((Func<RelayMode>) (() => this._relay.Mode), (Action<RelayMode>) (relayMode => this._relay.SetMode(relayMode)), RelayFragment.RelayModeLocKeyPrefix);
          this._inputASelector = this._root.Q<TransmitterSelector>("InputA", (string) null);
          this._transmitterSelectorInitializer.Initialize(this._inputASelector, (Func<Automator>) (() => this._relay.InputA), (Action<Automator>) (automator => this._relay.SetInputA(automator)));
          this._inputBSelector = this._root.Q<TransmitterSelector>("InputB", (string) null);
          this._transmitterSelectorInitializer.Initialize(this._inputBSelector, (Func<Automator>) (() => this._relay.InputB), (Action<Automator>) (automator => this._relay.SetInputB(automator)));
          this._modeDescription = this._root.Q<Label>("ModeDescription", (string) null);
          this._root.ToggleDisplayStyle(false);
          return this._root;
        }

        public void ShowFragment(BaseComponent entity)
        {
          if (!entity.TryGetComponent<Scripter>(out this._relay))
            return;
          this._root.ToggleDisplayStyle(true);
          this._textField.value = "test";
          this._dropdownItemsSetter.SetItems(this._modeDropdown, (IExtendedDropdownProvider) this._modeDropdownProvider);
          this._inputASelector.Show((BaseComponent) this._relay);
          this._inputBSelector.Show((BaseComponent) this._relay);
          this._showInputB = this._relay.UsesInputB;
        }

        public void UpdateFragment()
        {
          foreach (var inp in this._inputs)
          {
            if (inp._owner == null)
            {
              inp.Show(this._relay);
            }
          }
          if (!(bool) (BaseComponent) this._relay)
            return;
          this._inputASelector.UpdateStateIcon();
          if (this._showInputB != this._relay.UsesInputB)
          {
            this._showInputB = this._relay.UsesInputB;
            if (this._showInputB)
            {
              if ((bool) (BaseComponent) this._lastInputB)
                this._relay.SetInputB(this._lastInputB);
              this._inputBSelector.UpdateSelectedValue();
            }
          }
          if (this._showInputB)
          {
            this._inputBSelector.ToggleDisplayStyle(true);
            this._inputBSelector.UpdateStateIcon();
            this._lastInputB = this._relay.InputB;
          }
          else
            this._inputBSelector.ToggleDisplayStyle(false);
          this._modeDescription.text = this._relayModeDescriptions.GetDescription(this._relay.Mode);
        }

        public void ClearFragment()
        {
          this._relay = (Scripter) null;
          this._lastInputB = (Automator) null;
          this._modeDropdown.ClearItems();
          this._inputASelector.ClearItems();
          this._inputBSelector.ClearItems();
          this._root.ToggleDisplayStyle(false);
        }
        
        
    }
}