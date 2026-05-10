using System;
using Timberborn.Automation;
using Timberborn.AutomationBuildings;
using Timberborn.BaseComponentSystem;
using Timberborn.DuplicationSystem;
using Timberborn.Persistence;
using Timberborn.WorldPersistence;

namespace Mods.BLua.Scripts.Scripter
{
    public class Scripter : BaseComponent,
        IAwakableComponent,
        IPersistentEntity,
        IDuplicable<Relay>,
        IDuplicable,
        ICombinationalTransmitter,
        ITransmitter
    {
        public static readonly ComponentKey RelayKey = new ComponentKey(nameof (Relay));
        public static readonly PropertyKey<RelayMode> ModeKey = new PropertyKey<RelayMode>(nameof (Mode));
        public static readonly PropertyKey<Automator> InputAKey = new PropertyKey<Automator>(nameof (InputA));
        public static readonly PropertyKey<Automator> InputBKey = new PropertyKey<Automator>(nameof (InputB));
        public readonly ReferenceSerializer _referenceSerializer;
        public AutomatorConnection _inputA;
        public AutomatorConnection _inputB;
        public Automator _automator;

        public RelayMode Mode { get; set; }

        public Scripter(ReferenceSerializer referenceSerializer)
        {
          this._referenceSerializer = referenceSerializer;
        }

        public Automator InputA => this._inputA.Transmitter;

        public Automator InputB => this._inputB.Transmitter;

        public bool UsesInputB
        {
          get
          {
            switch (this.Mode)
            {
              case RelayMode.Not:
                return false;
              case RelayMode.And:
                return true;
              case RelayMode.Or:
                return true;
              case RelayMode.Xor:
                return true;
              case RelayMode.Passthrough:
                return false;
              default:
                throw new ArgumentOutOfRangeException($"Unexpected value: {this.Mode}");
            }
          }
        }

        public void Awake()
        {
          this._automator = this.GetComponent<Automator>();
          this._inputA = this._automator.AddInput();
          this._inputB = this._automator.AddInput();
        }

        public void Save(IEntitySaver entitySaver)
        {
          IObjectSaver component = entitySaver.GetComponent(Relay.RelayKey);
          component.Set<RelayMode>(Relay.ModeKey, this.Mode);
          if ((bool) (BaseComponent) this.InputA)
            component.Set<Automator>(Relay.InputAKey, this.InputA, this._referenceSerializer.Of<Automator>());
          if (!(bool) (BaseComponent) this.InputB)
            return;
          component.Set<Automator>(Relay.InputBKey, this.InputB, this._referenceSerializer.Of<Automator>());
        }

        public void Load(IEntityLoader entityLoader)
        {
          IObjectLoader component = entityLoader.GetComponent(Relay.RelayKey);
          this.Mode = component.Get<RelayMode>(Relay.ModeKey);
          Automator transmitter1;
          if (component.Has<Automator>(Relay.InputAKey) && component.GetObsoletable<Automator>(Relay.InputAKey, this._referenceSerializer.Of<Automator>(), out transmitter1))
            this._inputA.Connect(transmitter1);
          Automator transmitter2;
          if (!this.UsesInputB || !component.Has<Automator>(Relay.InputBKey) || !component.GetObsoletable<Automator>(Relay.InputBKey, this._referenceSerializer.Of<Automator>(), out transmitter2))
            return;
          this._inputB.Connect(transmitter2);
        }

        public void DuplicateFrom(Relay source)
        {
          this.SetMode(source.Mode);
          this._inputA.Connect(source.InputA);
          this._inputB.Connect(source.InputB);
          this.Evaluate();
        }

        public void SetMode(RelayMode relayMode)
        {
          this.Mode = relayMode;
          if (!this.UsesInputB)
            this._inputB.Disconnect();
          this.Evaluate();
        }

        public void SetInputA(Automator automator) => this._inputA.Connect(automator);

        public void SetInputB(Automator automator)
        {
          if (!this.UsesInputB)
            return;
          this._inputB.Connect(automator);
        }

        public void Evaluate()
        {
          Automator automator = this._automator;
          bool state;
          switch (this.Mode)
          {
            case RelayMode.Not:
              state = !this._inputA.BooleanState;
              break;
            case RelayMode.And:
              state = this._inputA.BooleanState && this._inputB.BooleanState;
              break;
            case RelayMode.Or:
              state = this._inputA.BooleanState || this._inputB.BooleanState;
              break;
            case RelayMode.Xor:
              state = this._inputA.BooleanState ^ this._inputB.BooleanState;
              break;
            case RelayMode.Passthrough:
              state = this._inputA.BooleanState;
              break;
            default:
              throw new ArgumentOutOfRangeException($"Unexpected value: {this.Mode}");
          }
          automator.SetState(state);
        }
    }
}