using Bindito.Core;
using Timberborn.EntityPanelSystem;

namespace Mods.BLua.Scripts.Scripter.UI
{
    [Context("Game")]
    internal class MultiLineTextUIConfigurator : Configurator
    {
        private class EntityPanelModuleProvider : IProvider<EntityPanelModule>
        {
            private readonly MultiLineTextInputFragment _fragment;

            public EntityPanelModuleProvider(MultiLineTextInputFragment fragment)
            {
                _fragment = fragment;
            }

            public EntityPanelModule Get()
            {
                EntityPanelModule.Builder builder = new EntityPanelModule.Builder();
                builder.AddTopFragment(_fragment);
                return builder.Build();
            }
        }

        protected override void Configure()
        {
            Bind<MultiLineTextInputFragment>().AsSingleton();
            MultiBind<EntityPanelModule>().ToProvider<EntityPanelModuleProvider>().AsSingleton();
        }
    }
}