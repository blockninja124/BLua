using System;
using System.Threading.Tasks;
using Lua;
using Lua.Standard;
using Timberborn.Automation;
using Timberborn.AutomationBuildings;
using Timberborn.BaseComponentSystem;
using Timberborn.DuplicationSystem;
using Timberborn.EntityNaming;
using Timberborn.Illumination;
using Timberborn.Persistence;
using Timberborn.WorldPersistence;
using UnityEngine;

namespace Mods.BLua.Scripts.Scripter
{
    public class Scripter : BaseComponent,
        IAwakableComponent,
        IPersistentEntity,
        IDuplicable<Scripter>,
        ICombinationalTransmitter,
        ISamplingTransmitter
    {
        public static readonly PropertyKey<string> TextInputKey = new (nameof (TextInput));
        public string TextInput { get; set; }
        
        private Automator _automator;        
        private readonly AutomatorRegistry _automatorRegistry;
        private ScripterSpec _scripterSpec;
        private bool _infiniteLoop;
        private CustomizableIlluminator _customIlluminator;
        private Illuminator _illuminator;

        public Scripter(AutomatorRegistry automatorRegistry)
        {
          _automatorRegistry = automatorRegistry;
        }
        
        public void SetTextInput(string value)
        {
          if (TextInput == value)
            return;
          _infiniteLoop = false;
          TextInput = value;
          Evaluate();
        }

        public void Awake()
        {
          _automator = GetComponent<Automator>();
          _scripterSpec = GetComponent<ScripterSpec>();
          _customIlluminator = GetComponent<CustomizableIlluminator>();
          _illuminator = GetComponent<Illuminator>();
        }

        public void Save(IEntitySaver entitySaver)
        {
          IObjectSaver component = entitySaver.GetComponent(Relay.RelayKey);
          component.Set(TextInputKey, TextInput);
        }

        public void Load(IEntityLoader entityLoader)
        {
          IObjectLoader component = entityLoader.GetComponent(Relay.RelayKey);
          TextInput = component.Has(TextInputKey) ? component.Get(TextInputKey) : "";
        }

        public void DuplicateFrom(Scripter source)
        {
          TextInput = source.TextInput;
          Evaluate();
        }

        public void Sample()
        {
          if (!_infiniteLoop)
          {
            Evaluate();
          }
        }

        async public void Evaluate()
        {
          try
          {
            // Create a LuaState
            var state = LuaState.Create();

            state.OpenStandardLibraries();

            state.Environment["getAuto"] = new LuaFunction((context, ct) =>
            {
              var arg0 = context.GetArgument<string>(0);
              var name = GenerateSortableEntityName(arg0);

              Automator tempAutomator = null;
              foreach (var automatorRegistrySortedTransmitterId in _automatorRegistry._sortedTransmitterIds)
              {
                if (automatorRegistrySortedTransmitterId.Key.SortableName == name)
                {
                  tempAutomator =
                    _automatorRegistry.FindTransmitterById(automatorRegistrySortedTransmitterId.Key.EntityId);
                  break;
                }
              }

              if (tempAutomator == null)
              {
                _infiniteLoop = true;
                throw new LuaRuntimeException(state, new Exception("Automator '" + arg0 + "' not found"));
              }

              context.Return(tempAutomator.State == AutomatorState.On);

              return new(1);
            });

            state.Environment["setColor"] = new LuaFunction((context, ct) => 
              {
                var arg0 = context.GetArgument<string>(0);

                if (ColorUtility.TryParseHtmlString(arg0, out var color))
                {
                  _customIlluminator.SetCustomColor(color);
                  _customIlluminator.SetIsCustomized(true);
                }
                else
                {
                  throw new LuaRuntimeException(state, new Exception("Unknown color: '" + arg0 + "'"));
                }
                
                
                return new(0);
              }
            );

            state.Environment["setColorRGB"] = new LuaFunction((context, ct) =>
            {
              var arg0 = context.GetArgument<float>(0);
              var arg1 = context.GetArgument<float>(1);
              var arg2 = context.GetArgument<float>(2);

              _customIlluminator.SetCustomColor(new Color(arg0, arg1, arg2));
              _customIlluminator.SetIsCustomized(true);

              return new(0);
            });

            state.Environment["setColorStrength"] = new LuaFunction((context, ct) => 
              {
                var arg0 = context.GetArgument<float>(0);

                _illuminator.SetStrength(arg0/10);
                
                return new(0);
              }
            );
            
          var luaTask = Task.Run(async () => await state.DoStringAsync(TextInput).AsTask());

            if (await Task.WhenAny(luaTask, Task.Delay(1000)) == luaTask)
            {
              var result = await luaTask;

              if (result.Length == 0)
              {
                throw new LuaRuntimeException(state, new Exception("Script did not return a bool value"));
              }
              var value = result[0].Read<bool>();

              _automator.SetState(value);
              if (_scripterSpec != null)
              {
                _scripterSpec.Text = "";
              }
            }
            else
            {
              throw new LuaRuntimeException(
                state,
                new Exception("Script timed out after 1 second"));
            }
          }
          catch (Exception e)
          {
            if (_scripterSpec != null)
            {
              _scripterSpec.Text = e.Message;
            }
            
            Debug.Log("Scripter error:");
            Debug.Log(e.Message);
            _automator.SetState(false);
          }
        }
        
        private static string GenerateSortableEntityName(string name)
        {
          return NamedEntity.DigitsRegex.Replace(name,  (digits => digits.Value.PadLeft(5, '0')));
        }
        
    }
}